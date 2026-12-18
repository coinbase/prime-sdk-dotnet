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
  /// Update Webhook Subscription.
  /// </summary>
  public class UpdateWebhookSubscriptionRequest(string portfolioId, string subscriptionId)
  {
    [JsonIgnore]
    public string PortfolioId { get; set; } = portfolioId;

    [JsonIgnore]
    public string SubscriptionId { get; set; } = subscriptionId;

    public string[] EventTypes { get; set; } = [];

    public string? TargetUrl { get; set; }

    public BetaWebhookAuthType? AuthType { get; set; }

    public BetaWebhookOAuthConfigInput OauthConfig { get; set; }

    public object? CustomHeaders { get; set; }

    public string? Description { get; set; }

    public bool? IsEnabled { get; set; }

    public string? UpdateMask { get; set; }

    public string? ExpectedVersion { get; set; }

    public class UpdateWebhookSubscriptionRequestBuilder
    {
      private string? _portfolioId;
      private string? _subscriptionId;
      private string[] _eventTypes;
      private string? _targetUrl;
      private BetaWebhookAuthType? _authType;
      private BetaWebhookOAuthConfigInput _oauthConfig;
      private object? _customHeaders;
      private string? _description;
      private bool? _isEnabled;
      private string? _updateMask;
      private string? _expectedVersion;

      public UpdateWebhookSubscriptionRequestBuilder WithPortfolioId(string portfolioId)
      {
        _portfolioId = portfolioId;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithSubscriptionId(string subscriptionId)
      {
        _subscriptionId = subscriptionId;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithEventTypes(string[] eventTypes)
      {
        _eventTypes = eventTypes;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithTargetUrl(string? targetUrl)
      {
        _targetUrl = targetUrl;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithAuthType(BetaWebhookAuthType? authType)
      {
        _authType = authType;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithOauthConfig(BetaWebhookOAuthConfigInput oauthConfig)
      {
        _oauthConfig = oauthConfig;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithCustomHeaders(object? customHeaders)
      {
        _customHeaders = customHeaders;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithDescription(string? description)
      {
        _description = description;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithIsEnabled(bool? isEnabled)
      {
        _isEnabled = isEnabled;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithUpdateMask(string? updateMask)
      {
        _updateMask = updateMask;
        return this;
      }

      public UpdateWebhookSubscriptionRequestBuilder WithExpectedVersion(string? expectedVersion)
      {
        _expectedVersion = expectedVersion;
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

      public UpdateWebhookSubscriptionRequest Build()
      {
        Validate();
        return new UpdateWebhookSubscriptionRequest(_portfolioId!, _subscriptionId!)
        {
          EventTypes = _eventTypes ?? [],
          TargetUrl = _targetUrl,
          AuthType = _authType,
          OauthConfig = _oauthConfig,
          CustomHeaders = _customHeaders,
          Description = _description,
          IsEnabled = _isEnabled,
          UpdateMask = _updateMask,
          ExpectedVersion = _expectedVersion,
        };
      }
    }
  }
}
