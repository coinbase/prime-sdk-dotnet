#!/usr/bin/env -S dotnet run --file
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

#:project ../../../Prime
#:project ../../
#:package Newtonsoft.Json@13.0.3

using System.CommandLine;
using CoinbaseSdk.Prime.Webhooks;
using CoinbaseSdk.Prime.Client;
using CoinbaseSdk.Prime.Common;

// Load environment variables
DotNetEnv.Env.TraversePath().Load();

var portfolioIdOption = new Option<string?>(
    name: "--portfolioId",
    description: "The Portfolio ID");

var subscriptionIdOption = new Option<string?>(
    name: "--subscriptionId",
    description: "The Subscription ID");

var eventIdOption = new Option<string?>(
    name: "--eventId",
    description: "The Event ID");

var rootCommand = new RootCommand("Get Webhook Delivery Attempts")
{
    portfolioIdOption,
    subscriptionIdOption,
    eventIdOption,
};

rootCommand.SetHandler((context) =>
{
    var portfolioId = context.ParseResult.GetValueForOption(portfolioIdOption);
    var subscriptionId = context.ParseResult.GetValueForOption(subscriptionIdOption);
    var eventId = context.ParseResult.GetValueForOption(eventIdOption);

    portfolioId ??= Environment.GetEnvironmentVariable("PRIME_PORTFOLIO_ID");

    if (string.IsNullOrEmpty(portfolioId))
    {
        Console.Error.WriteLine("Error: --portfolioId is required (or set PRIME_PORTFOLIO_ID env var).");
        Environment.ExitCode = 1;
        return;
    }

    if (string.IsNullOrEmpty(subscriptionId))
    {
        Console.Error.WriteLine("Error: --subscriptionId is required.");
        Environment.ExitCode = 1;
        return;
    }

    if (string.IsNullOrEmpty(eventId))
    {
        Console.Error.WriteLine("Error: --eventId is required.");
        Environment.ExitCode = 1;
        return;
    }

    try
    {
        Console.WriteLine($"Using PortfolioId: {portfolioId}");
        Console.WriteLine($"Using SubscriptionId: {subscriptionId}");
        Console.WriteLine($"Using EventId: {eventId}");

        var client = CoinbasePrimeClient.FromEnv();
        var webhooksService = new WebhooksService(client);

        var request = new GetWebhookDeliveryAttemptsRequest(portfolioId, subscriptionId, eventId);

        PrettyPrinter.PrintResponse("GetWebhookDeliveryAttemptsRequest", request);

        var response = webhooksService.GetWebhookDeliveryAttempts(request);

        PrettyPrinter.PrintResponse("GetWebhookDeliveryAttemptsResponse", response);

        Environment.ExitCode = 0;
    }
    catch (Exception ex)
    {
        PrettyPrinter.PrintError("Error calling GetWebhookDeliveryAttempts", ex);
        Environment.ExitCode = 1;
    }
});

return rootCommand.Invoke(args);
