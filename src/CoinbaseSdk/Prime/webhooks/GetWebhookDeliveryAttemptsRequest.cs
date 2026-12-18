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
  /// Get Webhook Delivery Attempts.
  /// </summary>
  public class GetWebhookDeliveryAttemptsRequest(string portfolioId, string subscriptionId, string eventId)
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    [JsonIgnore]
    public string SubscriptionId { get; set; } = subscriptionId;

    [JsonIgnore]
    public string EventId { get; set; } = eventId;

    public class GetWebhookDeliveryAttemptsRequestBuilder
    {
      private string? _portfolioId;
      private string? _subscriptionId;
      private string? _eventId;

      public GetWebhookDeliveryAttemptsRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public GetWebhookDeliveryAttemptsRequestBuilder WithSubscriptionId(string subscriptionId)
      {
        _subscriptionId = subscriptionId;
        return this;
      }

      public GetWebhookDeliveryAttemptsRequestBuilder WithEventId(string eventId)
      {
        _eventId = eventId;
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
        if (string.IsNullOrWhiteSpace(_eventId))
        {
          throw new CoinbaseClientException("EventId is required");
        }
      }

      public GetWebhookDeliveryAttemptsRequest Build()
      {
        Validate();
        return new GetWebhookDeliveryAttemptsRequest(_portfolioId!, _subscriptionId!, _eventId!)
        {
        };
      }
    }
  }
}
