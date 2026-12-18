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
  using CoinbaseSdk.Prime.Common;
  using CoinbaseSdk.Prime.Model.Enums;

  /// <summary>
  /// Get Webhook Delivery Logs.
  /// </summary>
  public class GetWebhookDeliveryLogsRequest(string portfolioId, string subscriptionId) : PaginatedRequest
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    [JsonIgnore]
    public string SubscriptionId { get; set; } = subscriptionId;

    public string? StatusFilter { get; set; }

    public string? EventTypeFilter { get; set; }

    public class GetWebhookDeliveryLogsRequestBuilder
    {
      private string? _portfolioId;
      private string? _subscriptionId;
      private string? _statusFilter;
      private string? _eventTypeFilter;
      private string? _cursor;
      private SortDirection? _sortDirection;
      private int? _limit;

      public GetWebhookDeliveryLogsRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithSubscriptionId(string subscriptionId)
      {
        _subscriptionId = subscriptionId;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithStatusFilter(string? statusFilter)
      {
        _statusFilter = statusFilter;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithEventTypeFilter(string? eventTypeFilter)
      {
        _eventTypeFilter = eventTypeFilter;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithCursor(string cursor)
      {
        _cursor = cursor;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithSortDirection(SortDirection sortDirection)
      {
        _sortDirection = sortDirection;
        return this;
      }

      public GetWebhookDeliveryLogsRequestBuilder WithLimit(int limit)
      {
        _limit = limit;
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

      public GetWebhookDeliveryLogsRequest Build()
      {
        Validate();
        return new GetWebhookDeliveryLogsRequest(_portfolioId!, _subscriptionId!)
        {
          StatusFilter = _statusFilter,
          EventTypeFilter = _eventTypeFilter,
          Cursor = _cursor,
          SortDirection = _sortDirection,
          Limit = _limit,
        };
      }
    }
  }
}
