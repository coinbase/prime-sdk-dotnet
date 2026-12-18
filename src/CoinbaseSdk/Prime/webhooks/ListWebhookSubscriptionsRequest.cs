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
  /// List Webhook Subscriptions.
  /// </summary>
  public class ListWebhookSubscriptionsRequest(string portfolioId) : PaginatedRequest
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    public bool? IncludeDisabled { get; set; }

    public string? EventTypeFilter { get; set; }

    public class ListWebhookSubscriptionsRequestBuilder
    {
      private string? _portfolioId;
      private bool? _includeDisabled;
      private string? _eventTypeFilter;
      private string? _cursor;
      private SortDirection? _sortDirection;
      private int? _limit;

      public ListWebhookSubscriptionsRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public ListWebhookSubscriptionsRequestBuilder WithIncludeDisabled(bool? includeDisabled)
      {
        _includeDisabled = includeDisabled;
        return this;
      }

      public ListWebhookSubscriptionsRequestBuilder WithEventTypeFilter(string? eventTypeFilter)
      {
        _eventTypeFilter = eventTypeFilter;
        return this;
      }

      public ListWebhookSubscriptionsRequestBuilder WithCursor(string cursor)
      {
        _cursor = cursor;
        return this;
      }

      public ListWebhookSubscriptionsRequestBuilder WithSortDirection(SortDirection sortDirection)
      {
        _sortDirection = sortDirection;
        return this;
      }

      public ListWebhookSubscriptionsRequestBuilder WithLimit(int limit)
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
      }

      public ListWebhookSubscriptionsRequest Build()
      {
        Validate();
        return new ListWebhookSubscriptionsRequest(_portfolioId!)
        {
          IncludeDisabled = _includeDisabled,
          EventTypeFilter = _eventTypeFilter,
          Cursor = _cursor,
          SortDirection = _sortDirection,
          Limit = _limit,
        };
      }
    }
  }
}
