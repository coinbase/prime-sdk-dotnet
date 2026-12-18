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
  using CoinbaseSdk.Core.Http;

  public interface IWebhooksService
  {
    /// <summary>
    /// Get Webhook Event Types.
    /// </summary>
    public GetWebhookEventTypesResponse GetWebhookEventTypes(
      CallOptions? options = null);

    public Task<GetWebhookEventTypesResponse> GetWebhookEventTypesAsync(
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Get Webhook Owner Stats.
    /// </summary>
    public GetWebhookOwnerStatsResponse GetWebhookOwnerStats(
      GetWebhookOwnerStatsRequest request,
      CallOptions? options = null);

    public Task<GetWebhookOwnerStatsResponse> GetWebhookOwnerStatsAsync(
      GetWebhookOwnerStatsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// List Webhook Subscriptions.
    /// </summary>
    public ListWebhookSubscriptionsResponse ListWebhookSubscriptions(
      ListWebhookSubscriptionsRequest request,
      CallOptions? options = null);

    public Task<ListWebhookSubscriptionsResponse> ListWebhookSubscriptionsAsync(
      ListWebhookSubscriptionsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Get Webhook Subscription.
    /// </summary>
    public GetWebhookSubscriptionResponse GetWebhookSubscription(
      GetWebhookSubscriptionRequest request,
      CallOptions? options = null);

    public Task<GetWebhookSubscriptionResponse> GetWebhookSubscriptionAsync(
      GetWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Get Webhook Delivery Logs.
    /// </summary>
    public GetWebhookDeliveryLogsResponse GetWebhookDeliveryLogs(
      GetWebhookDeliveryLogsRequest request,
      CallOptions? options = null);

    public Task<GetWebhookDeliveryLogsResponse> GetWebhookDeliveryLogsAsync(
      GetWebhookDeliveryLogsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Get Webhook Subscription Stats.
    /// </summary>
    public GetWebhookSubscriptionStatsResponse GetWebhookSubscriptionStats(
      GetWebhookSubscriptionStatsRequest request,
      CallOptions? options = null);

    public Task<GetWebhookSubscriptionStatsResponse> GetWebhookSubscriptionStatsAsync(
      GetWebhookSubscriptionStatsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Get Webhook Delivery Attempts.
    /// </summary>
    public GetWebhookDeliveryAttemptsResponse GetWebhookDeliveryAttempts(
      GetWebhookDeliveryAttemptsRequest request,
      CallOptions? options = null);

    public Task<GetWebhookDeliveryAttemptsResponse> GetWebhookDeliveryAttemptsAsync(
      GetWebhookDeliveryAttemptsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Create Webhook Subscription.
    /// </summary>
    public CreateWebhookSubscriptionResponse CreateWebhookSubscription(
      CreateWebhookSubscriptionRequest request,
      CallOptions? options = null);

    public Task<CreateWebhookSubscriptionResponse> CreateWebhookSubscriptionAsync(
      CreateWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Replay Webhook Event.
    /// </summary>
    public ReplayWebhookEventResponse ReplayWebhookEvent(
      ReplayWebhookEventRequest request,
      CallOptions? options = null);

    public Task<ReplayWebhookEventResponse> ReplayWebhookEventAsync(
      ReplayWebhookEventRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Rotate Webhook HMAC Secret.
    /// </summary>
    public RotateWebhookHMACSecretResponse RotateWebhookHMACSecret(
      RotateWebhookHMACSecretRequest request,
      CallOptions? options = null);

    public Task<RotateWebhookHMACSecretResponse> RotateWebhookHMACSecretAsync(
      RotateWebhookHMACSecretRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Send Webhook Simulation.
    /// </summary>
    public SendWebhookSimulationResponse SendWebhookSimulation(
      SendWebhookSimulationRequest request,
      CallOptions? options = null);

    public Task<SendWebhookSimulationResponse> SendWebhookSimulationAsync(
      SendWebhookSimulationRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Update Webhook Subscription.
    /// </summary>
    public UpdateWebhookSubscriptionResponse UpdateWebhookSubscription(
      UpdateWebhookSubscriptionRequest request,
      CallOptions? options = null);

    public Task<UpdateWebhookSubscriptionResponse> UpdateWebhookSubscriptionAsync(
      UpdateWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete Webhook Subscription.
    /// </summary>
    public DeleteWebhookSubscriptionResponse DeleteWebhookSubscription(
      DeleteWebhookSubscriptionRequest request,
      CallOptions? options = null);

    public Task<DeleteWebhookSubscriptionResponse> DeleteWebhookSubscriptionAsync(
      DeleteWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default);
  }
}
