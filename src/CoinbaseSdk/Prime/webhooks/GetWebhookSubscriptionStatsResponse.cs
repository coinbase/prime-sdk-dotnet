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
  using CoinbaseSdk.Prime.Model.Enums;

  /// <summary>
  /// Get Webhook Subscription Stats.
  /// </summary>
  public class GetWebhookSubscriptionStatsResponse
  {
    public string? SubscriptionId { get; set; }

    public BetaWebhookHealthStatus? HealthStatus { get; set; }

    public string? TotalEvents { get; set; }

    public string? Successful { get; set; }

    public string? Failed { get; set; }

    public double? SuccessRate { get; set; }

    public string? AvgLatencyMs { get; set; }

    public string? P95LatencyMs { get; set; }

    public string? P99LatencyMs { get; set; }

    public BetaWebhookEventTypeStats[] EventTypeBreakdown { get; set; } = [];

    public BetaWebhookRecentFailure[] RecentFailures { get; set; } = [];

    public string? InProgress { get; set; }

    public GetWebhookSubscriptionStatsResponse() { }
  }
}
