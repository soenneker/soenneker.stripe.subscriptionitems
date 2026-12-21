using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Stripe.SubscriptionItems.Tests;

public sealed class RequestTests
{
    [Test]
    public async Task Only_populated_idempotency_keys_are_sent(CancellationToken cancellationToken)
    {
        using var client = new RecordingStripeClient();
        using var util = new StripeSubscriptionItemsUtil(client);
        foreach (string? key in new string?[] { null, " ", "retry" })
        {
            await util.Create(new(), new Soenneker.Stripe.Client.StripeRequestOptions { IdempotencyKey = key }, cancellationToken);
            if (client.Key != (string.IsNullOrWhiteSpace(key) ? null : key))
                throw new InvalidOperationException("Unexpected idempotency header.");
        }
    }
}
