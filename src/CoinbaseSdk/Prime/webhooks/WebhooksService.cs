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
  using System.Net;
  using CoinbaseSdk.Core.Client;
  using CoinbaseSdk.Core.Http;
  using CoinbaseSdk.Core.Service;

  public class WebhooksService(ICoinbaseClient client) : CoinbaseService(client), IWebhooksService
  {
    /// <summary>
    /// Get Webhook Event Types.
    /// </summary>
    public GetWebhookEventTypesResponse GetWebhookEventTypes(
      CallOptions? options = null)
    {
      return Request<GetWebhookEventTypesResponse>(
        HttpMethod.Get,
        $"/webhooks/event-types",
        [HttpStatusCode.OK],
        null,
        options);
    }

    public Task<GetWebhookEventTypesResponse> GetWebhookEventTypesAsync(
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookEventTypesResponse>(
        HttpMethod.Get,
        $"/webhooks/event-types",
        [HttpStatusCode.OK],
        null,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Get Webhook Owner Stats.
    /// </summary>
    public GetWebhookOwnerStatsResponse GetWebhookOwnerStats(
      GetWebhookOwnerStatsRequest request,
      CallOptions? options = null)
    {
      return Request<GetWebhookOwnerStatsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/stats",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<GetWebhookOwnerStatsResponse> GetWebhookOwnerStatsAsync(
      GetWebhookOwnerStatsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookOwnerStatsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/stats",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// List Webhook Subscriptions.
    /// </summary>
    public ListWebhookSubscriptionsResponse ListWebhookSubscriptions(
      ListWebhookSubscriptionsRequest request,
      CallOptions? options = null)
    {
      return Request<ListWebhookSubscriptionsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<ListWebhookSubscriptionsResponse> ListWebhookSubscriptionsAsync(
      ListWebhookSubscriptionsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<ListWebhookSubscriptionsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Get Webhook Subscription.
    /// </summary>
    public GetWebhookSubscriptionResponse GetWebhookSubscription(
      GetWebhookSubscriptionRequest request,
      CallOptions? options = null)
    {
      return Request<GetWebhookSubscriptionResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        null,
        options);
    }

    public Task<GetWebhookSubscriptionResponse> GetWebhookSubscriptionAsync(
      GetWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookSubscriptionResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        null,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Get Webhook Delivery Logs.
    /// </summary>
    public GetWebhookDeliveryLogsResponse GetWebhookDeliveryLogs(
      GetWebhookDeliveryLogsRequest request,
      CallOptions? options = null)
    {
      return Request<GetWebhookDeliveryLogsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/deliveries",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<GetWebhookDeliveryLogsResponse> GetWebhookDeliveryLogsAsync(
      GetWebhookDeliveryLogsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookDeliveryLogsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/deliveries",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Get Webhook Subscription Stats.
    /// </summary>
    public GetWebhookSubscriptionStatsResponse GetWebhookSubscriptionStats(
      GetWebhookSubscriptionStatsRequest request,
      CallOptions? options = null)
    {
      return Request<GetWebhookSubscriptionStatsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/stats",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<GetWebhookSubscriptionStatsResponse> GetWebhookSubscriptionStatsAsync(
      GetWebhookSubscriptionStatsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookSubscriptionStatsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/stats",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Get Webhook Delivery Attempts.
    /// </summary>
    public GetWebhookDeliveryAttemptsResponse GetWebhookDeliveryAttempts(
      GetWebhookDeliveryAttemptsRequest request,
      CallOptions? options = null)
    {
      return Request<GetWebhookDeliveryAttemptsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/deliveries/{request.EventId}/attempts",
        [HttpStatusCode.OK],
        null,
        options);
    }

    public Task<GetWebhookDeliveryAttemptsResponse> GetWebhookDeliveryAttemptsAsync(
      GetWebhookDeliveryAttemptsRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<GetWebhookDeliveryAttemptsResponse>(
        HttpMethod.Get,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/deliveries/{request.EventId}/attempts",
        [HttpStatusCode.OK],
        null,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Create Webhook Subscription.
    /// </summary>
    public CreateWebhookSubscriptionResponse CreateWebhookSubscription(
      CreateWebhookSubscriptionRequest request,
      CallOptions? options = null)
    {
      return Request<CreateWebhookSubscriptionResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions",
        [HttpStatusCode.Created, HttpStatusCode.OK],
        request,
        options);
    }

    public Task<CreateWebhookSubscriptionResponse> CreateWebhookSubscriptionAsync(
      CreateWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<CreateWebhookSubscriptionResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions",
        [HttpStatusCode.Created, HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Replay Webhook Event.
    /// </summary>
    public ReplayWebhookEventResponse ReplayWebhookEvent(
      ReplayWebhookEventRequest request,
      CallOptions? options = null)
    {
      return Request<ReplayWebhookEventResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/events/{request.EventId}/replay",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<ReplayWebhookEventResponse> ReplayWebhookEventAsync(
      ReplayWebhookEventRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<ReplayWebhookEventResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/events/{request.EventId}/replay",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Rotate Webhook HMAC Secret.
    /// </summary>
    public RotateWebhookHMACSecretResponse RotateWebhookHMACSecret(
      RotateWebhookHMACSecretRequest request,
      CallOptions? options = null)
    {
      return Request<RotateWebhookHMACSecretResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/rotate-hmac-secret",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<RotateWebhookHMACSecretResponse> RotateWebhookHMACSecretAsync(
      RotateWebhookHMACSecretRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<RotateWebhookHMACSecretResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/rotate-hmac-secret",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Send Webhook Simulation.
    /// </summary>
    public SendWebhookSimulationResponse SendWebhookSimulation(
      SendWebhookSimulationRequest request,
      CallOptions? options = null)
    {
      return Request<SendWebhookSimulationResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/simulate",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<SendWebhookSimulationResponse> SendWebhookSimulationAsync(
      SendWebhookSimulationRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<SendWebhookSimulationResponse>(
        HttpMethod.Post,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}/simulate",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Update Webhook Subscription.
    /// </summary>
    public UpdateWebhookSubscriptionResponse UpdateWebhookSubscription(
      UpdateWebhookSubscriptionRequest request,
      CallOptions? options = null)
    {
      return Request<UpdateWebhookSubscriptionResponse>(
        HttpMethod.Patch,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        request,
        options);
    }

    public Task<UpdateWebhookSubscriptionResponse> UpdateWebhookSubscriptionAsync(
      UpdateWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<UpdateWebhookSubscriptionResponse>(
        HttpMethod.Patch,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        request,
        options,
        cancellationToken);
    }

    /// <summary>
    /// Delete Webhook Subscription.
    /// </summary>
    public DeleteWebhookSubscriptionResponse DeleteWebhookSubscription(
      DeleteWebhookSubscriptionRequest request,
      CallOptions? options = null)
    {
      return Request<DeleteWebhookSubscriptionResponse>(
        HttpMethod.Delete,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        null,
        options);
    }

    public Task<DeleteWebhookSubscriptionResponse> DeleteWebhookSubscriptionAsync(
      DeleteWebhookSubscriptionRequest request,
      CallOptions? options = null,
      CancellationToken cancellationToken = default)
    {
      return RequestAsync<DeleteWebhookSubscriptionResponse>(
        HttpMethod.Delete,
        $"/portfolios/{request.PortfolioId}/webhooks/subscriptions/{request.SubscriptionId}",
        [HttpStatusCode.OK],
        null,
        options,
        cancellationToken);
    }
  }
}
