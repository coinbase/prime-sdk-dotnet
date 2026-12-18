# Changelog

## [0.9.0] - 2026-DEC-18

### Added

- **`WebhooksService` (`IWebhooksService`)** with 13 endpoints: `GetWebhookEventTypes`, `GetWebhookOwnerStats`, `ListWebhookSubscriptions`, `GetWebhookSubscription`, `GetWebhookDeliveryLogs`, `GetWebhookSubscriptionStats`, `GetWebhookDeliveryAttempts`, `CreateWebhookSubscription`, `ReplayWebhookEvent`, `RotateWebhookHMACSecret`, `SendWebhookSimulation`, `UpdateWebhookSubscription`, and `DeleteWebhookSubscription`, plus runnable examples under `src/CoinbaseSdk/PrimeExample/examples/webhooks/`.
- **Order & spread models**: `SpreadConfig`, `SpreadDetails`, `SpreadLegDetails`, `SpreadPreview`, `Leg`, `LegPreview`, `OptionGreeks`, `VenueMarginPreview`, `LimitPriceType`, `SpreadLimitType`, and `MarginMode` on `CreateOrderRequest`, `GetOrderPreviewRequest`, and `GetOrderPreviewResponse`.
- **Quote & transfer fields**: `IsBuyExact` on `CreateQuoteRequest`/`CreateQuoteResponse`; `IdempotencyKey` on `CreateAdvancedTransferRequest`.
- **Webhook, margin, travel-rule, and fee models & enums**: `Webhook*` models/enums and per-endpoint webhook error subcode enums, `CoinbaseFee`, `CrossMarginPositionBreakdown`, `CrossMarginPrimeSpotMarginContribution`, `DecodedFunctionArgument`, `MarginCallThresholds`, `MarginThreshold`, `TravelRuleNationalId`, and related enums.

### Changed

- **Breaking**: `CreateOrderRequest.Side` and `GetOrderPreviewRequest.Side` (and their builder `WithSide` methods) are now nullable (`OrderSide?`) to support spread orders.
- **Breaking**: `GetCrossMarginRiskParametersResponse.MarginPeriodOfRisk` changed from `string?` to `double?` to match the OpenAPI `number` (`double`) schema.
- **Breaking**: Stripped the `Beta` prefix from `coinbase.public_rest_api.beta.*` schemas (matching `prime-sdk-java`), renaming `BetaRewardsRateTier` → `RewardsRateTier` and `BetaRewardsRateTierType` → `RewardsRateTierType`.
- **Generator**: `OpenApiSchemaCodegen` now maps OpenAPI `type: number` to `double?` instead of `string?`, fixing JSON deserialization on numeric response fields (`GetWebhookOwnerStatsResponse.OverallSuccessRate`, `GetWebhookSubscriptionStatsResponse.SuccessRate`, `GetCrossMarginRiskParametersResponse.MarginPeriodOfRisk`).

## [0.8.0] - 2026-SEP-08

### Added

- **`CoinbasePrimeException`** (and HTTP status subclasses such as **`PrimeBadRequestException`**, **`PrimeNotFoundException`**) expose API **`code`**, **`subcode`**, and **`trace_id`** from error bodies.
- Status-level **`\*ErrorCode`** enums now live under `src/CoinbaseSdk/Prime/model/errors` (`CoinbaseSdk.Prime.Model.Errors`) alongside Subcode enums.
- Example: `src/CoinbaseSdk/PrimeExample/examples/errors/HandleApiErrors.cs`
- **`EncryptedCredentialsDecoder`**: decrypts `RotateAPIKeyResponse.EncryptedCredentials` with HKDF-SHA256 + AES-256-GCM using the current signing key (BCL only).

### Changed

- Unsuccessful HTTP responses now throw **`CoinbasePrimeException`** (still a **`CoinbaseException`**) instead of a message-only exception that dropped status and error codes.
- **`GetXMLiquidation`** / **`ListXMLiquidations`** renamed to **`GetCrossMarginLiquidation`** / **`ListCrossMarginLiquidations`** (request/response types follow the same names).
- Reward rate methods drop the **`PrimeBeta_`** prefix: **`GetEntityRewardsRate`**, **`GetPortfolioRewardsRate`**.

## [0.7.0] - 2026-JUN-18

### Changed

- Moved the canonical repository to [coinbase/prime-sdk-dotnet](https://github.com/coinbase/prime-sdk-dotnet).
- Added GitHub Actions for format, lint, test, Salus security scan, and NuGet publish.
- Added `.github/CODEOWNERS` for `@coinbase/prime-sdk-dotnet-write` and `@coinbase/prime-sdk-dotnet-admin`.

### Notes

- No intentional API breaking changes; minor bump signals repository migration.
- Equivalent to **0.6.0** on coinbase-samples aside from repository and tooling.
- First NuGet release from the canonical repository; includes accumulated changes from unpublished **0.5.0** and **0.6.0**.

## [0.6.0] - 2026-JUN-17

### Added

#### New API Endpoints

**Financing Service**
- **`GetCrossMarginRiskParameters()`**: Cross-margin risk parameters for an entity (`GET /v1/entities/{entity_id}/cross_margin/risk_parameters`)
- **`GetMarketData()`**: Entity market data (`GET /v1/entities/{entity_id}/market_data`)
- **`GetCrossMarginPrimeOverview()`**: Prime cross-margin overview (`GET /v2/entities/{entity_id}/cross_margin/prime`)
- **`UpdateFundingSettings()`**: Update FCM funding settings (`POST /v1/entities/{entity_id}/funding_settings`)

**Advanced Transfer Service**
- **`GetPortfolioCounterpartyID()`**: Portfolio counterparty ID (`GET /v1/portfolios/{portfolio_id}/counterparty`)

#### New & Updated Models
- **`CrossMarginRiskParameters`**, **`TierPairRateEntry`**, **`CrossMarginPrimeMarginSummary`**, **`MarketData`**, **`CrossMarginPrimeDerivativesEquityBreakdown`**, **`CrossMarginPrimeRiskNettingInfo`**, **`CrossMarginPrimeSpotEquityBreakdown`**, **`CrossMarginPrimeXMPosition`**, **`PrimeXMMarginCallThresholds`**, **`PrimeXMMarginRequirementBreakdown`**, **`PrimeXMMarginThreshold`**, **`PrimeXMOffsetCreditBreakdown`**
- **`WalletStakingMetadata`**, **`ValidatorProvider`**, **`ValidatorUnstakePreview`**: Staking metadata, ETH validator provider, and per-validator unstake preview
- **`CreatePortfolioUnstakeRequest`**: Added `validator_provider`; `amount` is optional
- **`CreateStakeRequest`**, **`CreateUnstakeRequest`**: Added optional `metadata`
- **`Order`**, **`CreateQuoteRequest`**: `quote_duration_ms`
- **`PreviewUnstakeResponse`**: Added `wallet_id`, `wallet_address`, and `validators`

#### New Enums
- **`PrimeXMHealthStatus`**, **`PrimeXMMarginRequirementType`**, **`PrimeXMMarginThresholdType`**

#### New Examples
- `financing/GetCrossMarginRiskParameters.cs`, `GetMarketData.cs`, `GetCrossMarginPrimeOverview.cs`, `UpdateFundingSettings.cs`
- `advancedtransfer/GetPortfolioCounterpartyID.cs`

### Changed

- **`GetCrossMarginOverview()`**: Response summary fields aligned with the Prime API cross-margin overview shape
- **`GetPortfolioCounterpartyID()`**: Moved from **`PortfoliosService.GetPortfolioCounterparty`** to **`AdvancedTransferService`** (same HTTP route; update service accessor, method name, and namespaces)
- **`CoinbaseSdk.Core`**: Minimum version `0.2.1`
- **`CoinbasePrimeClient`**: Optional `IJsonUtility` injection; `WithApiBasePath()` and `WithApiVersion()` for versioned base paths
- **`Pagination.Builder`**: Builder methods renamed to `WithNextCursor`, `WithSortDirection`, `WithHasNext`

### Removed

- **`PortfoliosService.GetPortfolioCounterparty`**: Use **`AdvancedTransferService.GetPortfolioCounterpartyID`** instead
- **`ActivityCreationResponse`**: Activity fields are on concrete onchain address-book response types (`CreateOnchainAddressBookEntryResponse`, etc.)

## [0.5.0] - 2026-APR-7
### Added

- **New API Endpoints**
  - `FuturesService.GetFcmEquity`
  - `ProductsService.GetCandles`
  - `StakingService.GetStakingStatus`
  - `StakingService.GetUnstakingStatus`
  - `StakingService.PreviewUnstake`
  - `TransactionsService.ListAdvancedTransfers`
  - `TransactionsService.CreateAdvancedTransfer`
  - `TransactionsService.CancelAdvancedTransfer`
  - `TransactionsService.ListAdvancedTransferTransactions`
  - `TransactionsService.GetTransactionTravelRuleData`
  - `TransactionsService.SubmitDepositTravelRuleData`

- **New Examples** (run with `dotnet run --file <path>`)

  ```bash
  # Allocations
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/allocations/ListAllocationsByClientNettingId.cs --portfolioId <portfolio_id> --nettingId <netting_id>

  # Futures
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/futures/GetFcmEquity.cs --entityId <entity_id>

  # Onchain Address Book
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/onchainaddressbook/CreateOnchainAddressBookEntry.cs --portfolioId <portfolio_id> --addressGroup <address_group>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/onchainaddressbook/UpdateOnchainAddressBookEntry.cs --portfolioId <portfolio_id> --addressGroup <address_group>

  # Products
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/products/GetCandles.cs --portfolioId <portfolio_id> --productId BTC-USD --granularity ONE_HOUR

  # Staking
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/staking/GetStakingStatus.cs --portfolioId <portfolio_id> --walletId <wallet_id>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/staking/GetUnstakingStatus.cs --portfolioId <portfolio_id> --walletId <wallet_id>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/staking/PreviewUnstake.cs --portfolioId <portfolio_id> --walletId <wallet_id> --amount 1.0

  # Advanced Transfers
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/ListAdvancedTransfers.cs --portfolioId <portfolio_id>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/CreateAdvancedTransfer.cs --portfolioId <portfolio_id> --transferType BLIND_MATCH
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/CancelAdvancedTransfer.cs --portfolioId <portfolio_id> --advancedTransferId <transfer_id>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/ListAdvancedTransferTransactions.cs --portfolioId <portfolio_id> --advancedTransferId <transfer_id>

  # Onchain Transactions
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/CreateOnchainTransaction.cs --portfolioId <portfolio_id> --walletId <wallet_id> --rawUnsignedTxn <raw_txn>

  # Travel Rule
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/GetTransactionTravelRuleData.cs --portfolioId <portfolio_id> --transactionId <transaction_id>
  dotnet run --file src/CoinbaseSdk/PrimeExample/examples/transactions/SubmitDepositTravelRuleData.cs --portfolioId <portfolio_id> --transactionId <transaction_id>
  ```

- **New Domain Models**
  - `AdvancedTransfer`, `BlindMatchMetadata`, `CommissionDetailTotal`
  - `FcmScheduledMaintenance`, `FcmTradingSessionDetails`, `FundMovement`
  - `FutureProductDetails`, `PerpetualProductDetails`
  - `RequestToSubmitTravelRuleDataForAnExistingDepositTransaction`
  - `StakingStatus`, `TravelRuleData`, `ValidatorAllocation`, `ValidatorStakingInfo`

- **New Enums**
  - `AdvancedTransferState`, `AdvancedTransferType`, `ContractExpiryType`
  - `ExpiringContractStatus`, `FcmMarginHealthState`, `FcmTradingSessionClosedReason`
  - `FcmTradingSessionState`, `ProductType`, `RiskManagementType`
  - `SecondaryPermission`, `StakeType`

### Changed

- **SDK Generator overhaul** — `tools/model-generator` has been replaced by `tools/generator`, a
  fully OpenAPI-spec-driven multi-phase code generator. It now generates models, enums, request and
  response types, service interfaces, service implementations, and runnable example scripts directly
  from the Prime OpenAPI spec. Run with `dotnet run --project tools/generator`; use `--dry-run` or
  `--diff` to preview changes without writing files. See `tools/generator/README.md` for full usage.

### Removed

- **`tools/model-generator`** — superseded by `tools/generator` (see above).

## [0.4.0] - 2025-DEC-23

### Added

- **New API Endpoints**
  - `FinancingService.GetCrossMarginOverview`
  - `FinancingService.ListFinancingEligibleAssets`
  - `FinancingService.ListTradeFinanceObligations`
  - `FuturesService.GetFcmMarginCallDetails`
  - `FuturesService.GetFcmRiskLimits`
  - `FuturesService.GetFcmSettings`
  - `FuturesService.SetFcmSettings`
  - `OrdersService.EditOrder`
  - `OrdersService.ListOrderEditHistory`
  - `OrdersService.ListPortfolioFills`
  - `PortfoliosService.GetPortfolioCounterparty`
  - `StakingService.ClaimStakingRewards`
  - `StakingService.CreatePortfolioStake`
  - `StakingService.CreatePortfolioUnstake`
  - `StakingService.ListTransactionValidators`
  - `WalletsService.CreateWalletDepositAddress`
  - `WalletsService.ListWalletAddresses`

- **Comprehensive Examples**
  - Added examples for all SDK service methods across 19 categories:
    activities, addressbook, allocations, assets, balances, commission,
    financing, futures, invoice, onchainaddressbook, orders, paymentmethods,
    portfolios, positions, products, staking, transactions, users, wallets

- **Unit Tests**
  - `CoinbasePrimeClientTests`
  - `PaginatedRequestBuilderTests`
  - `PaginatedRequestTests`
  - `PrimeJsonSerializerOptionsFactoryTests`
  - `PrimeSerializationSmokeTests`

- **New Domain Models**
  - `Action`, `Activity`, `ActivityCreationResponse`, `ActivityLevel`
  - `Commission`, `CounterpartyDestination`
  - `ExistingLocate`, `FcmMarginCall`, `FcmMarginCallDetails`, `FcmRiskLimit`
  - `FcmMarginCallState`, `FcmMarginCallType`, `HierarchyType`
  - `MarginAddOnType`, `Network`, `NetworkFamily`
  - `OnchainTransactionDetails`, `OrderEdit`, `OrderFill`, `OrderStatus`
  - `PaginatedRequest`, `PaginatedRequestBuilder`, `PaginatedResponse`
  - `PaymentMethodDestination`, `PmAssetInfo`, `PortfolioBalanceType`
  - `PortfolioStakingMetadata`, `PortfolioUser`
  - `RfqProductDetails`, `RiskAssessment`, `SigningStatus`, `SortDirection`
  - `Transaction`
  - `UserRole`, `VisibilityStatus`, `WalletAddress`
  - `WalletCryptoDepositInstructions`, `WalletDepositInstructionType`
  - `WalletFiatDepositInstructions`, `WalletVisibility`
  - `Web3Asset`, `Web3Balance`, `Web3TransactionMetadata`

### Removed

- **Unused Classes**
  - `ListPortfolioStakingBalancesRequest` / `ListPortfolioStakingBalancesResponse`
  - `ListAggregatePositionsRequest` / `ListAggregatePositionsResponse`
  - `CreateOnchainAddressBookEntryResponse`
  - `UpdateOnchainAddressBookEntryResponse`
  - `DeleteOnchainAddressGroupResponse`
  - `QuoteResponse`
  - `StakingInitiateResponse`
  - `StakingUnstakeResponse`

### Fixed

- **WalletsService** - `CreateWalletDepositAddress`

### Changed

- **Method Renaming**
  - `GetActivityByActivityId` → `GetActivity`
  - `GetEntityActivityByActivityId` → `GetPortfolioActivity`
  - `GetPortfolioAddressBook` → `ListAddressBookEntries`
  - `GetPortfolioAllocations` → `ListPortfolioAllocations`
  - `GetAllocationsByClientNettingId` → `ListAllocationsByClientNettingId`
  - `GetOrderByOrderId` → `GetOrder`
  - `GetPortfolioById` → `GetPortfolio`
  - `GetTransactionByTransactionId` → `GetTransaction`
  - `GetWalletById` → `GetWallet`

- **Model Renaming**
  - `GetActivityByActivityIdRequest/Response` → `GetActivityRequest/Response`
  - `GetEntityActivityByActivityIdRequest` → `GetActivityRequest`
  - `GetActivityByActivityIdRequest` → `GetPortfolioActivityRequest`
  - `GetPortfolioAddressBookRequest/Response` → `ListAddressBookEntriesRequest/Response`
  - `GetOrderByOrderIdRequest/Response` → `GetOrderRequest/Response`
  - `GetPortfolioByIdRequest/Response` → `GetPortfolioRequest/Response`
  - `GetTransactionByTransactionIdRequest/Response` → `GetTransactionRequest/Response`
  - `GetWalletByIdRequest/Response` → `GetWalletRequest/Response`
  - `PMAssetInfo` → `PmAssetInfo`

- **Pagination**
  - Typed `SortDirection` enum
  - Standardized request patterns

- **Model Updates**
  - `OrderFill` - `ClientProductId`, `VenueFees`, `CesCommission`
  - `Transaction` - `NetworkFamily`
  - `CreateOrderRequest` - `NetworkFamily`
  - `CreateWithdrawalRequest`

## [0.3.0] - 2025-MAY-15

### Removed

- Common abstract classes BasePrimeRequest and BaseListRequest

### Added

- Entity Endpoints
  - ListEntityBalances
  - ListEntityPositions
  - ListAggregateEntityPositions
- Futures Endpoints
  - CancelEntityFuturesSweep
  - GetEntityFcmBalance
  - GetEntityPositions
  - ListEntityFuturesSweeps
  - ScheduleEntityFuturesSweeps
  - SetAutoSweep
- RFQ Endpoints
  - CreateQuoteRequest
  - AcceptQuote
- Prime Financing Endpoints
  - ListExistingLocations
  - ListInterestAccruals
  - ListPortfolioInterestAccruals
  - ListMarginCallSummaries
  - ListMarginConversions
  - GetEntityLocateAvailabilities
  - GetMarginInformation
  - GetPortfolioBuyingPower
  - GetPortfolioCreditInformation
  - GetPortfolioWithdrawalPower
  - GetTieredPricingFees
  - CreateNewLocates
- Prime Staking Endpoints
  - CreateStake
  - CreateUnstake
- Moved all models to one communal package for easier export
- Moved all Request/Response object to service specific package
