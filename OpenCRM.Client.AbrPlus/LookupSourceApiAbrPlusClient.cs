using AbrPlus.Integration.OpenCRM.Client.AbrPlus.Mapper;
using AbrPlus.Integration.OpenCRM.Enums;
using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using AbrPlus.Platform.Client;
using AbrPlus.Platform.Client.General;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.AbrPlus
{
    public class LookupSourceApiAbrPlusClient : CallStoreApiAbrPlusClient, ILookupSourceApiClient
    {
        private readonly string _baseUrl;
        private readonly IAbrPlusClient _abrPlusClient;
        private readonly ILogger _logger;


        public LookupSourceApiAbrPlusClient(string callStoreId, string callStoreName, string baseUrl, ApiKeyAuthorize auth, ILoggerFactory loggerFactory) : base(callStoreId, callStoreName, baseUrl, auth, loggerFactory)
        {
            _baseUrl = baseUrl;
            _abrPlusClient = new AbrPlusClient(baseUrl, auth, loggerFactory);
            _logger = loggerFactory.CreateLogger(GetType().Name);
        }

        private async Task<PaymentResponse> GetReceiptInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.ReceiptApiClientApi.ReceiptApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var receipt = result?.Data?.FirstOrDefault();
            if (receipt == null)
                return null;

            var response = new PaymentResponse { IdentityId = receipt.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = receipt.FinalValue;
            else if (decimal.TryParse(receipt.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetPaymentResultInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.PaymentApiClientApi.PaymentApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var payment = result?.Data?.FirstOrDefault();
            if (payment == null)
                return null;

            var response = new PaymentResponse { IdentityId = payment.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = payment.FinalValue;
            else if (decimal.TryParse(payment.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetQuoteInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.SalesQuoteApiClientApi.SalesQuoteApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var quote = result?.Data?.FirstOrDefault();
            if (quote == null)
                return null;

            var response = new PaymentResponse { IdentityId = quote.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = quote.FinalValue;
            else if (decimal.TryParse(quote.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetPurchaseInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.PurchaseInvoiceApiClientApi.PurchaseInvoiceApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var invoice = result?.Data?.FirstOrDefault();
            if (invoice == null)
                return null;

            var response = new PaymentResponse { IdentityId = invoice.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = invoice.FinalValue;
            else if (decimal.TryParse(invoice.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetReturnPurchaseInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.ReturnPurchaseInvoiceApiClientApi.ReturnPurchaseInvoiceApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var invoice = result?.Data?.FirstOrDefault();
            if (invoice == null)
                return null;

            var response = new PaymentResponse { IdentityId = invoice.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = invoice.FinalValue;
            else if (decimal.TryParse(invoice.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetReturnSaleInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.ReturnSalesInvoiceApiClientApi.ReturnSalesInvoiceApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var invoice = result?.Data?.FirstOrDefault();
            if (invoice == null)
                return null;

            var response = new PaymentResponse { IdentityId = invoice.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = invoice.FinalValue;
            else if (decimal.TryParse(invoice.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetPurchaseQuoteInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.PurchaseQuoteApiClientApi.PurchaseQuoteApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var invoice = result?.Data?.FirstOrDefault();
            if (invoice == null)
                return null;

            var response = new PaymentResponse { IdentityId = invoice.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = invoice.FinalValue;
            else if (decimal.TryParse(invoice.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.SalesInvoiceApiClientApi.SalesInvoiceApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var invoice = result?.Data?.FirstOrDefault();
            if (invoice == null)
                return null;

            var response = new PaymentResponse { IdentityId = invoice.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
                response.Amount = invoice.FinalValue;
            else if (decimal.TryParse(invoice.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<PaymentResponse> GetContractInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            var filters = new List<CrmObjectFilterExpressionQueryRequest>
            {
                new CrmObjectFilterExpressionQueryRequest
                {
                    Field = string.IsNullOrEmpty(lookupNumberFieldKey) ? "Number" : lookupNumberFieldKey,
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = billableObjectNumber
                }
            };

            if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
            {
                filters.Add(new CrmObjectFilterExpressionQueryRequest
                {
                    Field = "IdentityId",
                    LogicalOperator = FilterLogicalOperators.And,
                    Operator = FilterOperators.Equals,
                    Value = customerId.ToString()
                });
            }

            var result = await _abrPlusClient.General.ContractApiClientApi.ContractApi_FindAsync(
                new CrmObjectDynamicSearchQueryVM
                {
                    TypeKey = billableObjectTypeKey,
                    Queries = filters,
                    PageSize = 1
                });

            var contract = result?.Data?.FirstOrDefault();
            if (contract == null)
                return null;

            var response = new PaymentResponse { IdentityId = contract.IdentityId?.ToString() };
            if (string.IsNullOrEmpty(valueFieldKey))
            {
                if (contract.IncludedFields == null ||
                    !contract.IncludedFields.TryGetValue("FinalValue", out var finalValue) ||
                    !decimal.TryParse(finalValue, out var finalAmount))
                {
                    throw new InvalidOperationException("The contract lookup response does not contain FinalValue.");
                }

                response.Amount = finalAmount;
            }
            else if (decimal.TryParse(contract.ExtendedProperties?.FirstOrDefault(x => x.UserKey == valueFieldKey)?.Value, out var amount))
                response.Amount = amount;

            return response;
        }
        private async Task<IdentityResponse> GetIdentityById(Guid customerId)
        {
            var identity = await _abrPlusClient.General.IdentityApiClientApi.IdentityApi_GetAsync(
                new IdentityGetRequestVM
                {
                    Id = customerId,
                    ShowPreviews = true,
                    IncludeListFields = true
                });

            return identity.ToIdentityResponse();
        }
        private async Task<Guid> SaveVotingForm(string formCode, string questionCode, string callId, string refIdPrefix, string customerId, string input)
        {
            if (string.IsNullOrWhiteSpace(formCode))
                throw new ArgumentException("A voting form code is required.", nameof(formCode));
            if (string.IsNullOrWhiteSpace(questionCode))
                throw new ArgumentException("A voting question code is required.", nameof(questionCode));
            if (string.IsNullOrWhiteSpace(callId))
                throw new ArgumentException("A call ID is required.", nameof(callId));

            var refId = $"{refIdPrefix}_{callId}";
            var formApi = _abrPlusClient.General.FormApiClientApi;
            var searchResult = await formApi.FormApi_FindAsync(new CrmObjectDynamicSearchQueryVM
            {
                TypeKey = formCode,
                PageSize = 1,
                Queries = new[]
                {
                    new CrmObjectFilterExpressionQueryRequest
                    {
                        Field = "RefId",
                        LogicalOperator = FilterLogicalOperators.And,
                        Operator = FilterOperators.Equals,
                        Value = refId
                    }
                }
            });

            var form = searchResult.Data?.FirstOrDefault();
            var properties = new[]
            {
                new CrmObjectExtendedPropertyPostRequestVM { UserKey = questionCode, Value = input }
            };

            if (form != null)
            {
                var updated = await formApi.FormApi_UpdateAsync(new FormUpdateRequestVM
                {
                    CrmId = form.CrmId,
                    ExtendedProperties = properties
                }, nameof(FormUpdateRequestVM.ExtendedProperties));
                return updated.CrmId;
            }

            var created = await formApi.FormApi_CreateAsync(new FormPostRequestVM
            {
                CrmObjectTypeCode = formCode,
                RefId = refId,
                IdentityId = Guid.Parse(customerId),
                ExtendedProperties = properties
            });
            return created.CrmId;
        }

        public async Task<PaymentResponse> GetPaymentInfo(PaymentInfoRequest paymentInfoRequest)
        {
            try
            {
                var typeKey = paymentInfoRequest.BillableObjectTypeKey;
                if (string.IsNullOrWhiteSpace(typeKey))
                    return null;

                var result = await _abrPlusClient.General.CrmObjectTypeApiClientApi.CrmObjectTypeApi_SearchAsync(
                    new CrmObjectTypeSearchRequestVM { Code = typeKey });

                var crmObjectTypeInfo = result?.Items?.FirstOrDefault(item =>
                    string.Equals(item.Code, typeKey, StringComparison.OrdinalIgnoreCase));
                if (crmObjectTypeInfo == null)
                    return null;

                var crmObjectType = (CrmObjectTypes)crmObjectTypeInfo.CrmOjectTypeIndex;
                _logger.LogDebug("PayamgostarLookupSourceService GetPaymentInfo. CustomerRequest:{@CustomerRequest}, billableObjectTypeKey:{@billableObjectTypeKey}, billableObjectNumber:{@billableObjectNumber}, lookupNumberFieldKey:{@lookupNumberFieldKey}, valueFieldKey:{@valueFieldKey}, CrmObjectType:{@CrmObjectType}", paymentInfoRequest.CustomerRequest, paymentInfoRequest.BillableObjectTypeKey, paymentInfoRequest.BillableObjectNumber, paymentInfoRequest.LookupNumberFieldKey, paymentInfoRequest.ValueFieldKey, crmObjectType);

                switch (crmObjectType)
                {
                    case CrmObjectTypes.Invoice:
                        return await GetInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                              paymentInfoRequest.BillableObjectTypeKey,
                                              paymentInfoRequest.BillableObjectNumber,
                                              paymentInfoRequest.LookupNumberFieldKey,
                                              paymentInfoRequest.ValueFieldKey);
                    case CrmObjectTypes.Quote:
                        return await GetQuoteInfo(paymentInfoRequest.CustomerRequest,
                                            paymentInfoRequest.BillableObjectTypeKey,
                                            paymentInfoRequest.BillableObjectNumber,
                                            paymentInfoRequest.LookupNumberFieldKey,
                                            paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.Receipt:
                        return await GetReceiptInfo(paymentInfoRequest.CustomerRequest,
                                           paymentInfoRequest.BillableObjectTypeKey,
                                           paymentInfoRequest.BillableObjectNumber,
                                           paymentInfoRequest.LookupNumberFieldKey,
                                           paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.Contract:
                        return await GetContractInfo(paymentInfoRequest.CustomerRequest,
                                               paymentInfoRequest.BillableObjectTypeKey,
                                               paymentInfoRequest.BillableObjectNumber,
                                               paymentInfoRequest.LookupNumberFieldKey,
                                               paymentInfoRequest.ValueFieldKey);
                    case CrmObjectTypes.PurchaseInvoice:
                        return await GetPurchaseInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                            paymentInfoRequest.BillableObjectTypeKey,
                                            paymentInfoRequest.BillableObjectNumber,
                                            paymentInfoRequest.LookupNumberFieldKey,
                                            paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.ReturnPurchaseInvoice:
                        return await GetReturnPurchaseInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                           paymentInfoRequest.BillableObjectTypeKey,
                                           paymentInfoRequest.BillableObjectNumber,
                                           paymentInfoRequest.LookupNumberFieldKey,
                                           paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.ReturnSaleInvoice:
                        return await GetReturnSaleInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                         paymentInfoRequest.BillableObjectTypeKey,
                                         paymentInfoRequest.BillableObjectNumber,
                                         paymentInfoRequest.LookupNumberFieldKey,
                                         paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.PurchaseQuote:
                        return await GetPurchaseQuoteInfo(paymentInfoRequest.CustomerRequest,
                                        paymentInfoRequest.BillableObjectTypeKey,
                                        paymentInfoRequest.BillableObjectNumber,
                                        paymentInfoRequest.LookupNumberFieldKey,
                                        paymentInfoRequest.ValueFieldKey);

                    case CrmObjectTypes.Payment:
                        return await GetPaymentResultInfo(paymentInfoRequest.CustomerRequest,
                                       paymentInfoRequest.BillableObjectTypeKey,
                                       paymentInfoRequest.BillableObjectNumber,
                                       paymentInfoRequest.LookupNumberFieldKey,
                                       paymentInfoRequest.ValueFieldKey);

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetPaymentInfo, billableObjectNumber:{paymentInfoRequest.BillableObjectNumber}, billableObjectTypeKey:{paymentInfoRequest.BillableObjectTypeKey}, lookupNumberFieldKey:{paymentInfoRequest.LookupNumberFieldKey}");
            }

            return null;
        }
        public async Task<List<CrmObjectTypeResponse>> GetBillableObjectTypes()
        {
            var billableTypes = new HashSet<CrmObjectTypes>
            {
                CrmObjectTypes.Invoice,
                CrmObjectTypes.Quote,
                CrmObjectTypes.Receipt,
                CrmObjectTypes.Contract,
                CrmObjectTypes.PurchaseInvoice,
                CrmObjectTypes.ReturnPurchaseInvoice,
                CrmObjectTypes.ReturnSaleInvoice,
                CrmObjectTypes.PurchaseQuote,
                CrmObjectTypes.Payment
            };

            try
            {
                const int pageSize = 50;
                var types = new List<CrmObjectTypeResponse>();
                var fetchedCount = 0;

                for (var pageNumber = 1; ; pageNumber++)
                {
                    var page = await _abrPlusClient.General.CrmObjectTypeApiClientApi.CrmObjectTypeApi_SearchAsync(
                        new CrmObjectTypeSearchRequestVM { PageNumber = pageNumber, PageSize = pageSize });

                    if (page?.Items == null || page.Items.Count == 0)
                        return fetchedCount == 0 ? null : types;

                    types.AddRange(page.Items
                        .Where(item => billableTypes.Contains((CrmObjectTypes)item.CrmOjectTypeIndex) &&
                                       !string.IsNullOrEmpty(item.Code))
                        .Select(item => new CrmObjectTypeResponse { Key = item.Code, Name = item.Name }));

                    fetchedCount += page.Items.Count;
                    if (fetchedCount >= page.TotalCount)
                        return types;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBillableObjectTypes.");
                return null;
            }
        }
        public async Task<List<MoneyAccountResponse>> GetMoneyAccounts()
        {
            try
            {
                var accounts = await _abrPlusClient.Common.GeneralClientApi.MoneyAccountsAsync();
                if (accounts == null || accounts.Count == 0)
                    return null;

                return accounts
                    .Where(account => !string.IsNullOrEmpty(account.UserKey))
                    .Select(account => new MoneyAccountResponse
                    {
                        Key = account.UserKey,
                        Name = account.Name
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetMoneyAccounts");
                return null;
            }
        }
        public async Task<IdentityResponse> GetIdentityByCustomerInfo(CustomerRequest customerRequest)
        {
            try
            {
                if (Guid.TryParse(customerRequest?.CustomerId, out var customerId))
                    return await GetIdentityById(customerId);

                if (!string.IsNullOrWhiteSpace(customerRequest?.CustomerNo))
                    return await GetIdentityByCustomerNumber(new IdentityByCustomerNumberRequest
                    {
                        CustomerNumber = customerRequest.CustomerNo
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityByCustomerInfo. customerRequest: {@customerRequest}", customerRequest);
            }

            return null;
        }
        public async Task<CustomerInfoResponse> GetIdentityByPhoneNumber(IdentityByPhoneNumberRequest identityByPhoneNumberRequest)
        {
            var phoneNumber = identityByPhoneNumberRequest?.PhoneNumber;
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            try
            {
                var customer = await _abrPlusClient.General.IdentityApiClientApi
                    .IdentityApi_GetCustomerInfoByPhoneNumberAsync(phoneNumber);
                return customer.ToCustomerInfoResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityByPhoneNumber. phoneNumber: {PhoneNumber}", phoneNumber);
                return null;
            }
        }
        public async Task<IdentityResponse> GetIdentityByCustomerNumber(IdentityByCustomerNumberRequest identityByCustomerNumberRequest)
        {
            var customerNumber = identityByCustomerNumberRequest?.CustomerNumber;
            if (string.IsNullOrWhiteSpace(customerNumber))
                return null;

            try
            {
                var result = await _abrPlusClient.General.IdentityApiClientApi.IdentityApi_FindAsync(
                    new CrmObjectDynamicSearchQueryVM
                    {
                        PageSize = 1,
                        ShowPreviews = true,
                        Queries = new[]
                        {
                            new CrmObjectFilterExpressionQueryRequest
                            {
                                Field = "CustomerNumber",
                                LogicalOperator = FilterLogicalOperators.And,
                                Operator = FilterOperators.Equals,
                                Value = customerNumber
                            }
                        }
                    });

                var identity = result?.Data?.FirstOrDefault();
                return identity.ToIdentityResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityByCustomerNumber. customerNumber: {CustomerNumber}", customerNumber);
                return null;
            }
        }
        public async Task<CustomerInfoResponse> AuthenticCustomer(AuthenticateIdentityRequest userInfoByIdentityRequest)
        {
            if (string.IsNullOrWhiteSpace(userInfoByIdentityRequest?.CustomerNumber) ||
                string.IsNullOrWhiteSpace(userInfoByIdentityRequest.TelephonyPassword))
                return null;

            try
            {
                var customer = await _abrPlusClient.General.IdentityApiClientApi
                    .IdentityApi_GetAuthenticIdentityByCustomerNumberAndTelephonyPasswordAsync(
                        new AuthenticIdentityRequestVM
                        {
                            CustomerNumber = userInfoByIdentityRequest.CustomerNumber,
                            TelephonyPassword = userInfoByIdentityRequest.TelephonyPassword
                        });

                return customer.ToCustomerInfoResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in AuthenticCustomer. exceptionType: {ExceptionType}", ex.GetType().Name);
                return null;
            }
        }
        public async Task<IdentityContractStatusResponse> GetIdentityContractStatus(IdentityContractStatusRequest identityHasValidContractRequest)
        {
            var customerId = identityHasValidContractRequest?.CustomerRequest?.CustomerId;
            var contractKey = identityHasValidContractRequest?.ContractKey;
            if (!Guid.TryParse(customerId, out var identityId))
                return new IdentityContractStatusResponse { IsValid = false };

            try
            {
                var result = await _abrPlusClient.General.ContractApiClientApi.ContractApi_FindAsync(
                    new CrmObjectDynamicSearchQueryVM
                    {
                        TypeKey = contractKey,
                        PageSize = 1,
                        Queries = new[]
                        {
                            new CrmObjectFilterExpressionQueryRequest
                            {
                                Field = "IdentityId",
                                LogicalOperator = FilterLogicalOperators.And,
                                Operator = FilterOperators.Equals,
                                Value = identityId.ToString()
                            },
                            new CrmObjectFilterExpressionQueryRequest
                            {
                                Field = "EndDate",
                                LogicalOperator = FilterLogicalOperators.And,
                                Operator = FilterOperators.GreaterThanOrEqual,
                                Value = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
                            },
                            new CrmObjectFilterExpressionQueryRequest
                            {
                                Field = "BillableObjectTypeIndex",
                                LogicalOperator = FilterLogicalOperators.And,
                                Operator = FilterOperators.Equals,
                                Value = "2"
                            }
                        }
                    });

                return new IdentityContractStatusResponse { IsValid = result?.Data?.Any() == true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityContractStatus. customerId: {CustomerId}, contractKey: {ContractKey}", customerId, contractKey);
                return new IdentityContractStatusResponse { IsValid = false };
            }
        }
        public async Task<IdentityBalanceResponse> GetIdentityBalance(CustomerRequest customerRequest)
        {
            if (!Guid.TryParse(customerRequest?.CustomerId, out var customerId))
                return null;

            try
            {
                var identity = await _abrPlusClient.General.IdentityApiClientApi.IdentityApi_GetAsync(
                    new IdentityGetRequestVM { Id = customerId });

                if (identity?.Balance is decimal balance && balance < 0)
                    return new IdentityBalanceResponse { Balance = Math.Abs(balance) };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityBalance. customerRequest: {@customerRequest}", customerRequest);
            }

            return null;
        }
        public async Task<CardtableResponse> GetCardtable(CardtableRequest cardtableRequest)
        {
            if (!Guid.TryParse(cardtableRequest?.IdentityId, out var identityId))
                return null;

            try
            {
                var items = await _abrPlusClient.CrmObject.InboxClientApi.InboxAsync(
                    cardtableRequest.CrmObjectTypeKey, identityId, pageSize: 1);

                return new CardtableResponse
                {
                    TotalItemsCount = items?.Count ?? 0,
                    CardtableItems = items?.Select(item => item.ToCardtableItemResponse(identityId)).ToArray()
                        ?? Array.Empty<CardtableItemResponse>()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCardtable. crmObjectTypeKey: {CrmObjectTypeKey}, identityId: {IdentityId}",
                    cardtableRequest.CrmObjectTypeKey, identityId);
                return null;
            }
        }

        public async Task<BillableObjectTypePropsResponse> GetBillableObjectTypeProps(BillableObjectTypePropsRequest billableObjectTypePropsRequest)
        {
            const int textDisplayTypeIndex = 1;
            const int numberDisplayTypeIndex = 8;
            const int currencyDisplayTypeIndex = 9;

            var response = new BillableObjectTypePropsResponse();
            var typeKey = billableObjectTypePropsRequest?.BillableObjectTypeKey;
            if (string.IsNullOrWhiteSpace(typeKey))
                return response;

            try
            {
                var result = await _abrPlusClient.General.CrmObjectTypeApiClientApi.CrmObjectTypeApi_SearchAsync(
                    new CrmObjectTypeSearchRequestVM { Code = typeKey });

                var objectType = result?.Items?.FirstOrDefault(item =>
                    string.Equals(item.Code, typeKey, StringComparison.OrdinalIgnoreCase));
                var propertyGroup = objectType?.Groups?.OrderBy(group => group.Index).FirstOrDefault();
                if (propertyGroup == null || objectType.Properties == null)
                    return response;

                response.CRMObjectTypes = objectType.Properties
                    .Where(property => property.PropertyGroupId == propertyGroup.Id &&
                        (property.PropertyDisplayTypeIndex == textDisplayTypeIndex ||
                         property.PropertyDisplayTypeIndex == numberDisplayTypeIndex ||
                         property.PropertyDisplayTypeIndex == currencyDisplayTypeIndex))
                    .Select(property => new CrmObjectTypeResponse { Key = property.UserKey, Name = property.Name })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBillableObjectTypeProps. billableObjectTypeKey: {BillableObjectTypeKey}", typeKey);
            }

            return response;
        }
        public async Task<CreateInvoiceResponse> CreateInvoice(CreateSalesInvoiceRequest createSalesInvoiceRequest)
        {
            var result = await _abrPlusClient.General.SalesInvoiceApiClientApi.SalesInvoiceApi_CreateAsync(
                createSalesInvoiceRequest.ToVm());
            return new CreateInvoiceResponse { InvoiceId = result.CrmId.ToString() };
        }
        public async Task<SendPaymentLinkToUserResponse> SendPaymentLinkToUser(SendPaymentLinkToUserRequest sendPaymentLinkToUserRequest)
        {
            try
            {
                var result = await _abrPlusClient.General.PaymentLinkApiClientApi.PaymentLinkApi_CreateAsync(
                    new CreatePaymentLinkVM
                    {
                        IdentityId = Guid.Parse(sendPaymentLinkToUserRequest.PaymentInfo.IdentityId),
                        Amount = sendPaymentLinkToUserRequest.PaymentInfo.Amount,
                        ExpireAfterDays = 7,
                        Description = string.Empty,
                        MoneyAccountUserKey = sendPaymentLinkToUserRequest.MoneyAccountUserKey,
                        MobilePhoneNumber = sendPaymentLinkToUserRequest.MobileNumber
                    });

                return new SendPaymentLinkToUserResponse
                {
                    IsSuccess = result.IsSuccess,
                    Message = result.IsSuccess ? string.Empty : result.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendPaymentLinkToUser. moneyAccountUserKey: {MoneyAccountUserKey}",
                    sendPaymentLinkToUserRequest?.MoneyAccountUserKey);

                return new SendPaymentLinkToUserResponse { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<List<UserExtensionResponse>> GetUserExtensions(UserExtensionRequest userExtenstionsRequest)
        {
            if (userExtenstionsRequest == null)
                return null;

            try
            {
                var extensions = await _abrPlusClient.Call.CRMClientApi.GetUserExtensionsAsync(
                    userExtenstionsRequest.TelephonySystemKey, userExtenstionsRequest.Username);

                return extensions?.Select(extension => new UserExtensionResponse { Extension = extension.Code }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserExtensions. username: {Username}", userExtenstionsRequest.Username);
                return null;
            }
        }
        public async Task<UserExtensionResponse> GetUserDefaultExtension(UserExtensionRequest userExtensionRequest)
        {
            if (userExtensionRequest == null)
                return null;

            try
            {
                var extension = await _abrPlusClient.Call.CRMClientApi.GetUserDefaultExtensionAsync(
                    userExtensionRequest.TelephonySystemKey, userExtensionRequest.Username);

                return extension == null ? null : new UserExtensionResponse { Extension = extension.Code };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserDefaultExtension. username: {Username}, telephonySystemKey: {TelephonySystemKey}",
                    userExtensionRequest.Username, userExtensionRequest.TelephonySystemKey);
                return null;
            }
        }
        public async Task<UserExtensionResponse> GetUserManagerExtension(UserManagerByExtensionRequest userManagerByExtensionRequest)
        {
            if (userManagerByExtensionRequest == null)
                return null;

            try
            {
                var extensions = await _abrPlusClient.Call.CRMClientApi.GetUserHelperExtensionByAsync(
                    userManagerByExtensionRequest.TsKey, userManagerByExtensionRequest.UserExtenstion);

                var extension = extensions?.FirstOrDefault();
                return extension == null ? null : new UserExtensionResponse { Extension = extension.Code };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserManagerExtension. telephonySystemKey: {TelephonySystemKey}, extension: {Extension}",
                    userManagerByExtensionRequest.TsKey, userManagerByExtensionRequest.UserExtenstion);
                return null;
            }
        }


        public async Task<SubmitQueueOperatorVotingResponse> SubmitQueueOperatorVoting(SubmitQueueOperatorVotingRequest submitQueueOperatorVotingRequest)
        {
            var formId = await SaveVotingForm(
                submitQueueOperatorVotingRequest.VotingFormCode,
                submitQueueOperatorVotingRequest.VotingQuestionCode,
                submitQueueOperatorVotingRequest.CallId,
                "QueueOperatorVoting",
                submitQueueOperatorVotingRequest.CustomerId,
                submitQueueOperatorVotingRequest.Input);

            return new SubmitQueueOperatorVotingResponse { Id = formId.ToString() };
        }
        public async Task<SubmitVotingResponse> SubmitVoting(SubmitVotingRequest submitVotingRequest)
        {
            var formId = await SaveVotingForm(
                submitVotingRequest.VotingFormCode,
                submitVotingRequest.VotingQuestionCode,
                submitVotingRequest.CallId,
                "Voting",
                submitVotingRequest.CustomerId,
                submitVotingRequest.Input);

            return new SubmitVotingResponse { Id = formId.ToString() };
        }


        public void Dispose()
        {

        }
    }
}