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
  using CoinbaseSdk.Prime.Model;

  /// <summary>
  /// Get Webhook Owner Stats.
  /// </summary>
  public class GetWebhookOwnerStatsResponse
  {
    public string? TotalSubscriptions { get; set; }

    public string? ActiveSubscriptions { get; set; }

    public string? TotalEvents { get; set; }

    public double? OverallSuccessRate { get; set; }

    public string? AvgLatencyMs { get; set; }

    public BetaWebhookSubscriptionSummary[] Subscriptions { get; set; } = [];

    public BetaWebhookRecentFailure[] RecentFailures { get; set; } = [];

    public GetWebhookOwnerStatsResponse() { }
  }
}
