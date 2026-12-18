/*
 * Copyright 2026-present Coinbase Global, Inc.
 *
 *  Licensed under the Apache License, Version 2.0 (the "License");
 *  you may not use this file except in compliance with the License.
 *  You may obtain a copy of the License at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 *  Unless required by applicable law or agreed to in writing, software
 *  distributed under the License is distributed on an "AS IS" BASIS,
 *  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *  See the License for the specific language governing permissions and
 *  limitations under the License.
 */

namespace CoinbaseSdk.Prime.Webhooks
{
  using System.Text.Json.Serialization;
  using CoinbaseSdk.Core.Error;

  /// <summary>
  /// Get Webhook Subscription Stats.
  /// </summary>
  public class GetWebhookSubscriptionStatsRequest(string portfolioId, string subscriptionId)
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    [JsonIgnore]
    public string SubscriptionId { get; set; } = subscriptionId;

    public string? Period { get; set; }

    public class GetWebhookSubscriptionStatsRequestBuilder
    {
      private string? _portfolioId;
      private string? _subscriptionId;
      private string? _period;

      public GetWebhookSubscriptionStatsRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public GetWebhookSubscriptionStatsRequestBuilder WithSubscriptionId(string subscriptionId)
      {
        _subscriptionId = subscriptionId;
        return this;
      }

      public GetWebhookSubscriptionStatsRequestBuilder WithPeriod(string? period)
      {
        _period = period;
        return this;
      }

      private void Validate()
      {
        if (string.IsNullOrWhiteSpace(_portfolioId))
        {
          throw new CoinbaseClientException("PortfolioId is required");
        }
        if (string.IsNullOrWhiteSpace(_subscriptionId))
        {
          throw new CoinbaseClientException("SubscriptionId is required");
        }
      }

      public GetWebhookSubscriptionStatsRequest Build()
      {
        Validate();
        return new GetWebhookSubscriptionStatsRequest(_portfolioId!, _subscriptionId!)
        {
          Period = _period,
        };
      }
    }
  }
}
