
using FluentEmail.Core;
using Microsoft.EntityFrameworkCore;
using OutboxPattern.BackgrondService.API.Context;

namespace OutboxPattern.BackgrondService.API.BackgroundServices
{
    public sealed class OrderBackgroundService(IServiceProvider serviceProvider) : BackgroundService
    {
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            return base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scoped = serviceProvider.CreateScope())
            {
                var context = scoped.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var fluentEmail = scoped.ServiceProvider.GetRequiredService<IFluentEmail>();

                while (!stoppingToken.IsCancellationRequested)
                {
                    var outboxes = await context.GetOrderOutboxes
                                    .Where(x => !x.IsCompleted)
                                    .OrderBy(x => x.CreateAt)
                                    .ToListAsync();

                    foreach (var item in outboxes)
                    {
                        try
                        {
                            if (item.TryCount >= 3)
                            {
                                item.IsCompleted = true;
                                item.IsFailed = true;
                                item.CompleteDate = DateTimeOffset.Now;
                                item.FailMessage = "Mail gönderimi başarısız";

                                continue;
                            }

                            var order = await context.GetOrders.FirstAsync(p => p.Id == item.OrderId, stoppingToken);

                            var responseSendMail = await fluentEmail
                                           .To(order.CustomerEmail)
                                           .Subject("Outbox Pattern Order Deneme Maili")
                                           .Body($"Bu mail {item.OrderId} nolu Siparişin başarılı olarak alındığı anlamında geliyor.")
                                           .SendAsync(stoppingToken);

                            if (responseSendMail.Successful)
                            {
                                item.IsCompleted = true;
                                item.CompleteDate = DateTimeOffset.Now;                                
                            }
                            else
                            {
                                item.TryCount++;
                            }
                        }
                        catch (Exception ex)
                        {
                            item.TryCount++;

                            if (item.TryCount >= 3)
                            {
                                item.IsFailed = true;
                                item.IsCompleted = true;
                                item.FailMessage += ex.ToString();
                                item.CompleteDate = DateTimeOffset.Now;
                            }
                        }

                        await Task.Delay(TimeSpan.FromMilliseconds(1));
                    }

                    await context.SaveChangesAsync();
                    await Task.Delay(TimeSpan.FromMinutes(1));
                }
            }
        }
    }
}
