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
  using CoinbaseSdk.Prime.Model;
  using CoinbaseSdk.Prime.Model.Enums;

  /// <summary>
  /// Create Webhook Subscription.
  /// </summary>
  public class CreateWebhookSubscriptionRequest(string portfolioId)
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    public string[] EventTypes { get; set; } = [];

    public string? TargetUrl { get; set; }

    public BetaWebhookAuthType? AuthType { get; set; }

    public BetaWebhookOAuthConfigInput OauthConfig { get; set; }

    public object? CustomHeaders { get; set; }

    public string? Description { get; set; }

    public string? IdempotencyKey { get; set; }

    public class CreateWebhookSubscriptionRequestBuilder
    {
      private string? _portfolioId;
      private string[] _eventTypes;
      private string? _targetUrl;
      private BetaWebhookAuthType? _authType;
      private BetaWebhookOAuthConfigInput _oauthConfig;
      private object? _customHeaders;
      private string? _description;
      private string? _idempotencyKey;

      public CreateWebhookSubscriptionRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithEventTypes(string[] eventTypes)
      {
        _eventTypes = eventTypes;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithTargetUrl(string? targetUrl)
      {
        _targetUrl = targetUrl;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithAuthType(BetaWebhookAuthType? authType)
      {
        _authType = authType;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithOauthConfig(BetaWebhookOAuthConfigInput oauthConfig)
      {
        _oauthConfig = oauthConfig;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithCustomHeaders(object? customHeaders)
      {
        _customHeaders = customHeaders;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithDescription(string? description)
      {
        _description = description;
        return this;
      }

      public CreateWebhookSubscriptionRequestBuilder WithIdempotencyKey(string? idempotencyKey)
      {
        _idempotencyKey = idempotencyKey;
        return this;
      }

      private void Validate()
      {
        if (string.IsNullOrWhiteSpace(_portfolioId))
        {
          throw new CoinbaseClientException("PortfolioId is required");
        }
      }

      public CreateWebhookSubscriptionRequest Build()
      {
        Validate();
        return new CreateWebhookSubscriptionRequest(_portfolioId!)
        {
          EventTypes = _eventTypes ?? [],
          TargetUrl = _targetUrl,
          AuthType = _authType,
          OauthConfig = _oauthConfig,
          CustomHeaders = _customHeaders,
          Description = _description,
          IdempotencyKey = _idempotencyKey,
        };
      }
    }
  }
}
