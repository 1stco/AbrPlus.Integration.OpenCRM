using AbrPlus.Integration.OpenCRM.Client.PayamGostar.Helper;
using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PayamGostarClient;
using PgContractService;
using PgCrmObjectService;
using PgCrmObjectType;
using PgEPayService;
using PgIdentityService;
using PgInvoiceService;
using PgMoneyAccountService;
using PgPaymentService;
using PgUserService;
using SeptaKit.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.PayamGostar
{
    public class LookupSourceApiPayamGostarClient : CallStoreApiPayamGostarClient, ILookupSourceApiClient
    {
        private IPgClient _pgClient;
        private DateTime _nextClientCreateDate;
        private readonly string _host;
        private readonly string _username;
        private readonly string _password;
        private readonly ILogger _logger;

        public LookupSourceApiPayamGostarClient(string lookupSourceId,
                                                string callStoreName,
                                                string host,
                                                string username,
                                                string password,
                                                ILoggerFactory loggerFactory)
            : base(lookupSourceId, callStoreName, host, username, password, loggerFactory)
        {
            _host = host;
            _username = username;
            _password = password;
            _logger = loggerFactory.CreateLogger(GetType().Name);
        }

        protected IPgClient MyIPgClient
        {
            get
            {
                if (_pgClient == null || _nextClientCreateDate < DateTime.Now)
                {
                    _pgClient = Create(_host, _username, _password);
                    _nextClientCreateDate = DateTime.Now.AddHours(1);
                }

                return _pgClient;
            }
        }
        private IPgClient Create(string endPointAddress, string userName, string password)
        {
            return new PgClientFactory().Create(endPointAddress, new PgCredentials()
            {
                Username = userName,
                Password = password
            });
        }

        public ICrmObjectTypeChannel CreateCrmObjectTypeClient()
        {
            return new PayamgostarApiClientFactory<ICrmObjectTypeChannel>().Create(_host);
        }
        public ICrmObjectChannel CreateCrmObjectClient()
        {
            return new PayamgostarApiClientFactory<ICrmObjectChannel>().Create(_host);
        }
        public IIdentityChannel CreateIdentityClient()
        {
            return new PayamgostarApiClientFactory<IIdentityChannel>().Create(_host);
        }
        public IUserChannel CreateUserClient()
        {
            return new PayamgostarApiClientFactory<IUserChannel>().Create(_host);
        }
        public IContractChannel CreateContractClient()
        {
            return new PayamgostarApiClientFactory<IContractChannel>().Create(_host);
        }
        public IEpayChannel CreateEpayClient()
        {
            return new PayamgostarApiClientFactory<IEpayChannel>().Create(_host);
        }
        public IInvoiceChannel CreateInvoiceClient()
        {
            return new PayamgostarApiClientFactory<IInvoiceChannel>().Create(_host);
        }
        public IPaymentChannel CreatePaymnetClient()
        {
            return new PayamgostarApiClientFactory<IPaymentChannel>().Create(_host);
        }
        public IMoneyAccountChannel CreateMoneyAccountClient()
        {
            return new PayamgostarApiClientFactory<IMoneyAccountChannel>().Create(_host);
        }
        private PaymentResponse GetReceiptInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            if (string.IsNullOrEmpty(lookupNumberFieldKey))
            {
                query = $"Number==\"{billableObjectNumber}\"";
            }
            else
            {
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";
            }

            using (var paymentChannel = CreatePaymnetClient())
            {
                var paymentInfoResult = paymentChannel.SearchReceipt(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (paymentInfoResult.Success &&
                    paymentInfoResult.PaymentInfoList != null &&
                    paymentInfoResult.PaymentInfoList.Length > 0)
                {
                    var payment = paymentInfoResult.PaymentInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (payment.IdentityId.HasValue)
                        paymentResponse.IdentityId = payment.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = payment.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = payment.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = payment.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetPaymentResultInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            if (string.IsNullOrEmpty(lookupNumberFieldKey))
            {
                query = $"Number==\"{billableObjectNumber}\"";
            }
            else
            {
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";
            }

            using (var paymentChannel = CreatePaymnetClient())
            {
                var paymentInfoResult = paymentChannel.SearchPayment(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (paymentInfoResult.Success &&
                    paymentInfoResult.PaymentInfoList != null &&
                    paymentInfoResult.PaymentInfoList.Length > 0)
                {
                    var payment = paymentInfoResult.PaymentInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (payment.IdentityId.HasValue)
                        paymentResponse.IdentityId = payment.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = payment.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = payment.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = payment.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetQuoteInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchQuote(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetPurchaseInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchPurchaseInvoice(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetReturnPurchaseInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchReturnPurchaseInvoice(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetReturnSaleInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchReturnSaleInvoice(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetPurchaseQuoteInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            if (string.IsNullOrEmpty(lookupNumberFieldKey))
            {
                query = $"Number==\"{billableObjectNumber}\"";
            }
            else
            {
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";
            }

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchPurchaseQuote(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetInvoiceInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;
            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var invoiceChannel = CreateInvoiceClient())
            {
                var invoiceInfoResult = invoiceChannel.SearchInvoice(_username,
                                                                     _password,
                                                                     billableObjectTypeKey,
                                                                     query);
                if (invoiceInfoResult.Success &&
                    invoiceInfoResult.InvoiceInfoList != null &&
                    invoiceInfoResult.InvoiceInfoList.Length > 0)
                {
                    var invoice = invoiceInfoResult.InvoiceInfoList[0];


                    paymentResponse = new PaymentResponse();
                    if (invoice.IdentityId.HasValue)
                        paymentResponse.IdentityId = invoice.IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = invoice.FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = invoice.ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        private PaymentResponse GetContractInfo(CustomerRequest customerRequest, string billableObjectTypeKey, string billableObjectNumber, string lookupNumberFieldKey, string valueFieldKey)
        {
            PaymentResponse paymentResponse = null;

            var query = string.Empty;

            if (customerRequest != null)
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    query = $"IdentityId==\"{customerId}\" & ";
                }
            }

            // LookupNumberFieldKey
            if (string.IsNullOrEmpty(lookupNumberFieldKey))
                query = $"Number==\"{billableObjectNumber}\"";
            else
                query = $"{lookupNumberFieldKey}==\"{billableObjectNumber}\"";

            using (var contractChannel = CreateContractClient())
            {
                var contractInfoResult = contractChannel.SearchContract(_username,
                                                                        _password,
                                                                        billableObjectTypeKey,
                                                                        query);
                if (contractInfoResult.Success &&
                    contractInfoResult.ContractInfoList != null &&
                    contractInfoResult.ContractInfoList.Length > 0)
                {
                    paymentResponse = new PaymentResponse();

                    if (contractInfoResult.ContractInfoList[0].IdentityId.HasValue)
                        paymentResponse.IdentityId = contractInfoResult.ContractInfoList[0].IdentityId.Value.ToString();

                    if (string.IsNullOrEmpty(valueFieldKey))
                    {
                        paymentResponse.Amount = contractInfoResult.ContractInfoList[0].FinalValue;
                    }
                    else
                    {
                        decimal res = 0;
                        var invoinceByLookupField = contractInfoResult.ContractInfoList[0].ExtendedProperties.FirstOrDefault(x => x.UserKey == lookupNumberFieldKey);
                        if (invoinceByLookupField != null)
                        {
                            var invoinceByValueField = contractInfoResult.ContractInfoList[0].ExtendedProperties.FirstOrDefault(x => x.UserKey == valueFieldKey);
                            if (decimal.TryParse(invoinceByValueField.Value.ToString(), out res))
                            {
                                paymentResponse.Amount = res;
                            }
                        }
                    }
                }

                return paymentResponse;
            }
        }
        public async Task<List<CrmObjectTypeResponse>> GetBillableObjectTypes()
        {
            try
            {
                using (var crmObjectType = CreateCrmObjectTypeClient())
                {
                    var lstCrmObjectType = crmObjectType.GetCrmObjectTypeList(_username, _password, null);
                    if (lstCrmObjectType != null && lstCrmObjectType.CrmObjectTypeList != null && lstCrmObjectType.CrmObjectTypeList.Length > 0)
                    {
                        var crmObjectTypes = new[]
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

                        var lstBillableObjects = lstCrmObjectType.CrmObjectTypeList.Where(x => crmObjectTypes.Contains(x.CrmObjectType) &&
                                                                  x.UserKey != "");
                        if (lstBillableObjects != null)
                        {
                            return await Task.FromResult(lstBillableObjects.Select(x => new CrmObjectTypeResponse
                            {
                                Key = x.UserKey,
                                Name = x.Name
                            }).ToList());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBillableObjectTypes.");
            }

            return null;
        }
        public async Task<List<MoneyAccountResponse>> GetMoneyAccounts()
        {
            try
            {
                using (var moneyAccountChannel = CreateMoneyAccountClient())
                {
                    var moneyAccountListInfo = moneyAccountChannel.GetMoneyAccountList(_username, _password, 0, 50);
                    if (moneyAccountListInfo != null && moneyAccountListInfo.Items != null && moneyAccountListInfo.Items.Length > 0)
                    {
                        var lstmoneyAccounts = moneyAccountListInfo.Items.Where(x => x.UserKey != "");
                        if (lstmoneyAccounts != null)
                        {
                            return await Task.FromResult(lstmoneyAccounts.Select(x => new MoneyAccountResponse
                            {
                                Key = x.UserKey,
                                Name = x.Name
                            }).ToList());
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetMoneyAccounts");
            }

            return null;
        }
        public async Task<IdentityResponse> GetIdentityByCustomerInfo(CustomerRequest customerRequest)
        {
            try
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    using (var identityChannel = CreateIdentityClient())
                    {
                        return await Task.FromResult(identityChannel.FindIdentityById(_username, _password, customerId).IdentityInfo.ToDto());
                    }
                }
                if (string.IsNullOrEmpty(customerRequest.CustomerNo))
                {
                    return await GetIdentityByCustomerNumber(new IdentityByCustomerNumberRequest { CustomerNumber = customerRequest.CustomerNo });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetIdentityByCustomerInfo. customerRequest: {@customerRequest}", customerRequest);
            }

            _logger.LogDebug("GetIdentityByCustomerInfo result is null. {@customerRequest}", customerRequest);
            return null;
        }
        public async Task<IdentityResponse> GetIdentityByPhoneNumber(IdentityByPhoneNumberRequest identityByPhoneNumberRequest)
        {
            try
            {
                using (var identityChannel = CreateIdentityClient())
                {
                    return await Task.FromResult(identityChannel.FindIdentityByPhoneNumber(_username, _password, identityByPhoneNumberRequest.PhoneNumber).IdentityInfo.ToDto());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetIdentityByPhoneNumber. phoneNumber:{identityByPhoneNumberRequest.PhoneNumber}");
            }

            _logger.LogDebug($"GetIdentityByPhoneNumber, FindIdentityByPhoneNumber result is null. {nameof(identityByPhoneNumberRequest.PhoneNumber)}:{identityByPhoneNumberRequest.PhoneNumber}");
            return null;
        }
        public async Task<IdentityResponse> GetIdentityByCustomerNumber(IdentityByCustomerNumberRequest identityByCustomerNumberRequest)
        {
            try
            {
                using (var identityChannel = CreateIdentityClient())
                {
                    var result = identityChannel.SearchIdentity(_username, _password, string.Empty,
                        $"CustomerNumber==\"{identityByCustomerNumberRequest.CustomerNumber}\"");
                    if (result.Success)
                    {
                        if (result.IdentityInfoList.Length == 0)
                        {
                            _logger.LogDebug($"GetIdentityByCustomerNumber, SearchIdentity result is success but identityInfoList is empty." +
                                $" {nameof(identityByCustomerNumberRequest.CustomerNumber)}:{identityByCustomerNumberRequest.CustomerNumber}");
                            return null;
                        }
                        else
                            return await Task.FromResult(result.IdentityInfoList[0].ToDto());
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetIdentityByCustomerNumber. customerNumber:{identityByCustomerNumberRequest.CustomerNumber}");
            }

            _logger.LogDebug($"GetIdentityByCustomerNumber, SearchIdentity result is null. {nameof(identityByCustomerNumberRequest.CustomerNumber)}:{identityByCustomerNumberRequest.CustomerNumber}");
            return null;
        }
        public async Task<IdentityContractStatusResponse> GetIdentityContractStatus(IdentityContractStatusRequest identityHasValidContractRequest)
        {
            try
            {
                using (var contractChannel = CreateContractClient())
                {
                    var contracts = contractChannel.SearchContract(_username, _password, identityHasValidContractRequest.ContractKey,
                        $"IdentityId==\"{identityHasValidContractRequest.CustomerRequest.CustomerId}\"");
                    if (!contracts.Success)
                    {
                        _logger.LogDebug("IdentityHasValidContract, SearchContract result is not success. customerInfo:{@customerInfo}, contractKey:{contractKey}",
                            identityHasValidContractRequest.CustomerRequest, identityHasValidContractRequest.ContractKey);
                        return await Task.FromResult(new IdentityContractStatusResponse { IsValid = false });
                    }

                    foreach (var contract in contracts.ContractInfoList)
                    {
                        if (contract.EndDate != null)
                        {
                            if (contract.EndDate.Value.Date.AddDays(1) > DateTime.Now)
                            {
                                if (contract.BillableObjectState == "User.GeneralPropertyItem.BillableObjectState_2" || contract.BillableObjectState == "تایید و شماره گذاری شده")
                                {
                                    return await Task.FromResult(new IdentityContractStatusResponse { IsValid = true });
                                }
                                else
                                {
                                    _logger.LogDebug("IdentityHasValidContract, SearchContract found but BillableObjectState is not 'User.GeneralPropertyItem.BillableObjectState_2' or 'تایید و شماره گذاری شده'. customerInfo:{@customerInfo}, contractKey:{@contractKey}", identityHasValidContractRequest.CustomerRequest, identityHasValidContractRequest.ContractKey);
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in IdentityHasValidContract. customerInfo: {@customerInfo}, contractKey: {@contractKey}", identityHasValidContractRequest.CustomerRequest, identityHasValidContractRequest.ContractKey);
            }

            _logger.LogDebug("IdentityHasValidContract result is false. customerInfo:{@customerInfo}, contractKey:{@contractKey}", identityHasValidContractRequest.CustomerRequest, identityHasValidContractRequest.ContractKey);
            return await Task.FromResult(new IdentityContractStatusResponse { IsValid = false });
        }

        public async Task<List<UserExtensionResponse>> GetUserExtensions(UserExtensionRequest userExtenstionsRequest)
        {
            _logger.LogDebug($"GetUserExtensions. username:{userExtenstionsRequest.Username}");

            try
            {
                using (var userChannel = CreateUserClient())
                {
                    return await Task.FromResult(userChannel.GetUserExtensions(_username, _password, userExtenstionsRequest.Username)?.TelephonySystems?.FirstOrDefault(x => x.Key == userExtenstionsRequest.TelephonySystemKey)?.Extensions.Select(e => e.ToDto()).ToList());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetUserExtensions. username:{userExtenstionsRequest.Username}");
            }

            _logger.LogDebug($"GetUserExtensions, GetUserExtensions result is null. {nameof(userExtenstionsRequest.Username)}:{userExtenstionsRequest.Username}");
            return null;
        }
        public async Task<UserExtensionResponse> GetUserDefaultExtension(UserExtensionRequest userExtensionRequest)
        {
            _logger.LogDebug($"GetUserDefaultExtension. username:{userExtensionRequest.Username}, telephonySystemKey:{userExtensionRequest.TelephonySystemKey}");

            try
            {
                using (var userChannel = CreateUserClient())
                {
                    var userTelephonySystemInfo = userChannel.GetUserExtensions(_username, _password, userExtensionRequest.Username);
                    if (userTelephonySystemInfo != null &&
                        userTelephonySystemInfo.TelephonySystems != null &&
                        userTelephonySystemInfo.TelephonySystems.Length > 0)
                    {
                        var telephonySystem = userTelephonySystemInfo.TelephonySystems.FirstOrDefault(x => x.Key == userExtensionRequest.TelephonySystemKey);
                        if (telephonySystem != null)
                        {
                            var extensions = telephonySystem.Extensions;
                            if (extensions != null && extensions.Length > 0)
                            {
                                return await Task.FromResult(new UserExtensionResponse { Extension = extensions.First().Name });
                            }
                            else
                            {
                                _logger.LogDebug($"GetUserDefaultExtension, TelephonySystem extension is null or empty.");
                            }
                        }
                        else
                        {
                            _logger.LogDebug($"GetUserDefaultExtension, TelephonySystem is not found with the given key.");
                        }
                    }
                    else
                    {
                        _logger.LogDebug($"GetUserDefaultExtension, UserTelephonySystemInfo is null or empty.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetUserDefaultExtension, username:{userExtensionRequest.Username}, telephonySystemKey:{userExtensionRequest.TelephonySystemKey}");
            }

            _logger.LogDebug($"GetUserExtenstion, GetUserDefaultExtension result is empty. {nameof(userExtensionRequest.Username)}:{userExtensionRequest.Username}, {nameof(userExtensionRequest.TelephonySystemKey)}:{userExtensionRequest.TelephonySystemKey}");
            return null;
        }
        public async Task<UserExtensionResponse> GetUserManagerExtension(UserManagerByExtensionRequest userManagerByExtensionRequest)
        {
            _logger.LogDebug($"GetUserManagerExtension. {nameof(userManagerByExtensionRequest.TsKey)}:{userManagerByExtensionRequest.TsKey}, {nameof(userManagerByExtensionRequest.UserExtenstion)}:{userManagerByExtensionRequest.UserExtenstion}");

            try
            {
                using (var userChannel = CreateUserClient())
                {
                    var result = userChannel.GetUserHelperExtensionBy(_username,
                                                                      _password,
                                                                      userManagerByExtensionRequest.UserExtenstion);
                    if (result.Success)
                        return await Task.FromResult(new UserExtensionResponse { Extension = result.HelperExtension });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetUserManagerExtension. {nameof(userManagerByExtensionRequest.UserExtenstion)}:{userManagerByExtensionRequest.UserExtenstion}");
            }

            _logger.LogDebug($"GetUserManagerExtension result is null. {nameof(userManagerByExtensionRequest.TsKey)}:{userManagerByExtensionRequest.TsKey}, {nameof(userManagerByExtensionRequest.UserExtenstion)}:{userManagerByExtensionRequest.UserExtenstion}");
            return null;
        }
        public async Task<IdentityBalanceResponse> GetIdentityBalance(CustomerRequest customerRequest)
        {
            try
            {
                Guid customerId;
                if (Guid.TryParse(customerRequest.CustomerId, out customerId))
                {
                    using (var identityChannel = CreateIdentityClient())
                    {
                        var identityInfoResult = identityChannel.FindIdentityById(_username, _password, new Guid(customerRequest.CustomerId));
                        if (identityInfoResult.Success &&
                            identityInfoResult.IdentityInfo != null &&
                            identityInfoResult.IdentityInfo.Balance.HasValue &&
                            identityInfoResult.IdentityInfo.Balance.Value < 0)
                        {
                            return await Task.FromResult(new IdentityBalanceResponse { Balance = Math.Abs(identityInfoResult.IdentityInfo.Balance.Value) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCustomerBalance. customerRequest: {@customerRequest}", customerRequest);
            }

            _logger.LogDebug("GetCustomerBalance result is null. customerRequest:{@customerRequest}", customerRequest);
            return null;
        }
        public async Task<CardtableResponse> GetCardtable(CardtableRequest cardtableRequest)
        {
            _logger.LogDebug($"GetCardtable. crmObjectTypeKey:{cardtableRequest.CrmObjectTypeKey}, identityId:{cardtableRequest.IdentityId}");

            try
            {
                using (var crmObjectTypeChannel = CreateCrmObjectTypeClient())
                {
                    return await Task.FromResult(crmObjectTypeChannel.GetCardtable(_username,
                                                             _password,
                                                             null,
                                                             null,
                                                             cardtableRequest.CrmObjectTypeKey,
                                                             new Guid(cardtableRequest.IdentityId),
                                                             SortOperator.Desc,
                                                             0,
                                                             1).ToDto());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetCardtable, crmObjectTypeKey:{cardtableRequest.CrmObjectTypeKey}, identityId:{cardtableRequest.IdentityId}");
            }

            return null;
        }
        public async Task<CreateInvoiceResponse> CreateInvoice(CreateSalesInvoiceRequest createSalesInvoiceRequest)
        {
            var result = MyIPgClient.GetSalesInvoiceClient().CallCreate(createSalesInvoiceRequest.ToSalesInvoiceCreateModel());
            return await Task.FromResult(new CreateInvoiceResponse
            {
                InvoiceId = result.CrmId
            });
        }
        public async Task<EncryptCrmObjectResponse> EncryptCrmObjectAsync(EncryptCrmObjectRequest encryptCrmObjectRequest)
        {
            var crmId = string.Empty;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_host);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var formContent = new FormUrlEncodedContent(new[]
                {
                  new KeyValuePair<string, string>("grant_type", "password"),
                  new KeyValuePair<string, string>("username", _username),
                  new KeyValuePair<string, string>("password", _password),
                });

                HttpResponseMessage responseMessage = await client.PostAsync("/api/v2/auth/login", formContent);
                var responseJson = await responseMessage.Content.ReadAsStringAsync();
                var jObj = JObject.Parse(responseJson);
                var token = jObj.GetValue("AccessToken").ToString();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = await client.PostAsync("/api/v2/encryptor/encryptcrmobjectguid?id=" + encryptCrmObjectRequest.Guid, null);
                if (Res.IsSuccessStatusCode)
                {
                    var crmIdResponse = Res.Content.ReadAsStringAsync().Result;
                    crmId = JsonConvert.DeserializeObject<string>(crmIdResponse);
                }
            }
            return new EncryptCrmObjectResponse { EncryptedObject = crmId };
        }
        public async Task<BillableObjectTypePropsResponse> GetBillableObjectTypeProps(BillableObjectTypePropsRequest billableObjectTypePropsRequest)
        {
            try
            {
                using (var crmObjectType = CreateCrmObjectTypeClient())
                {
                    var crmObjectTypeInfo = crmObjectType.GetCrmObjectTypeInfo(_username, _password, billableObjectTypePropsRequest.BillableObjectTypeKey);
                    if (crmObjectTypeInfo != null &&
                        crmObjectTypeInfo.PropertyGroups != null &&
                        crmObjectTypeInfo.PropertyGroups.Length > 0 &&
                        crmObjectTypeInfo.PropertyGroups[0].Properties != null &&
                        crmObjectTypeInfo.PropertyGroups[0].Properties.Length > 0)
                    {
                        var propertyDisplayTypes = new[]
                        {
                    PropertyDisplayType.Text,
                    PropertyDisplayType.Currency,
                    PropertyDisplayType.Number
                };
                        var props = crmObjectTypeInfo.PropertyGroups[0].Properties.Where(x => propertyDisplayTypes.Contains(x.PropertyDisplayType.Value));
                        if (props != null)
                        {
                            return await Task.FromResult(new BillableObjectTypePropsResponse
                            {
                                CRMObjectTypes = props.Select(x => new CrmObjectTypeResponse
                                {
                                    Key = x.UserKey,
                                    Name = x.Name
                                }).ToList()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetBillableObjectTypeProps. billableObjectTypeKey:{billableObjectTypePropsRequest.BillableObjectTypeKey}");
            }

            return new BillableObjectTypePropsResponse();
        }
        public async Task<PaymentResponse> GetPaymentInfo(PaymentInfoRequest paymentInfoRequest)
        {
            try
            {
                using (var crmObjectType = CreateCrmObjectTypeClient())
                {
                    var crmObjectTypeInfo = crmObjectType.GetCrmObjectTypeInfo(_username, _password, paymentInfoRequest.BillableObjectTypeKey);
                    if (crmObjectTypeInfo != null)
                    {
                        _logger.LogDebug("PayamgostarLookupSourceService GetPaymentInfo. CustomerRequest:{@CustomerRequest}, billableObjectTypeKey:{@billableObjectTypeKey}, billableObjectNumber:{@billableObjectNumber}, lookupNumberFieldKey:{@lookupNumberFieldKey}, valueFieldKey:{@valueFieldKey}, CrmObjectType:{@CrmObjectType}", paymentInfoRequest.CustomerRequest, paymentInfoRequest.BillableObjectTypeKey, paymentInfoRequest.BillableObjectNumber, paymentInfoRequest.LookupNumberFieldKey, paymentInfoRequest.ValueFieldKey, crmObjectTypeInfo.CrmObjectType);

                        switch (crmObjectTypeInfo.CrmObjectType)
                        {
                            case CrmObjectTypes.Invoice:
                                var invoiceResult = GetInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                                      paymentInfoRequest.BillableObjectTypeKey,
                                                      paymentInfoRequest.BillableObjectNumber,
                                                      paymentInfoRequest.LookupNumberFieldKey,
                                                      paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = invoiceResult.Amount, IdentityId = invoiceResult.IdentityId });
                            case CrmObjectTypes.Quote:
                                var quoteResult = GetQuoteInfo(paymentInfoRequest.CustomerRequest,
                                                    paymentInfoRequest.BillableObjectTypeKey,
                                                    paymentInfoRequest.BillableObjectNumber,
                                                    paymentInfoRequest.LookupNumberFieldKey,
                                                    paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = quoteResult.Amount, IdentityId = quoteResult.IdentityId });

                            case CrmObjectTypes.Receipt:
                                var receiptResult = GetReceiptInfo(paymentInfoRequest.CustomerRequest,
                                                   paymentInfoRequest.BillableObjectTypeKey,
                                                   paymentInfoRequest.BillableObjectNumber,
                                                   paymentInfoRequest.LookupNumberFieldKey,
                                                   paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = receiptResult.Amount, IdentityId = receiptResult.IdentityId });

                            case CrmObjectTypes.Contract:
                                var contractResult = GetContractInfo(paymentInfoRequest.CustomerRequest,
                                                       paymentInfoRequest.BillableObjectTypeKey,
                                                       paymentInfoRequest.BillableObjectNumber,
                                                       paymentInfoRequest.LookupNumberFieldKey,
                                                       paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = contractResult.Amount, IdentityId = contractResult.IdentityId });
                            case CrmObjectTypes.PurchaseInvoice:
                                var purchaseInvoiceResult = GetPurchaseInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                                    paymentInfoRequest.BillableObjectTypeKey,
                                                    paymentInfoRequest.BillableObjectNumber,
                                                    paymentInfoRequest.LookupNumberFieldKey,
                                                    paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = purchaseInvoiceResult.Amount, IdentityId = purchaseInvoiceResult.IdentityId });

                            case CrmObjectTypes.ReturnPurchaseInvoice:
                                var returnPurchaseInvoiceResult = GetReturnPurchaseInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                                   paymentInfoRequest.BillableObjectTypeKey,
                                                   paymentInfoRequest.BillableObjectNumber,
                                                   paymentInfoRequest.LookupNumberFieldKey,
                                                   paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = returnPurchaseInvoiceResult.Amount, IdentityId = returnPurchaseInvoiceResult.IdentityId });

                            case CrmObjectTypes.ReturnSaleInvoice:
                                var returnSaleInvoiceResult = GetReturnSaleInvoiceInfo(paymentInfoRequest.CustomerRequest,
                                                 paymentInfoRequest.BillableObjectTypeKey,
                                                 paymentInfoRequest.BillableObjectNumber,
                                                 paymentInfoRequest.LookupNumberFieldKey,
                                                 paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = returnSaleInvoiceResult.Amount, IdentityId = returnSaleInvoiceResult.IdentityId });

                            case CrmObjectTypes.PurchaseQuote:
                                var purchaseQuoteResult = GetPurchaseQuoteInfo(paymentInfoRequest.CustomerRequest,
                                                paymentInfoRequest.BillableObjectTypeKey,
                                                paymentInfoRequest.BillableObjectNumber,
                                                paymentInfoRequest.LookupNumberFieldKey,
                                                paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = purchaseQuoteResult.Amount, IdentityId = purchaseQuoteResult.IdentityId });

                            case CrmObjectTypes.Payment:
                                var paymentResult = GetPaymentResultInfo(paymentInfoRequest.CustomerRequest,
                                               paymentInfoRequest.BillableObjectTypeKey,
                                               paymentInfoRequest.BillableObjectNumber,
                                               paymentInfoRequest.LookupNumberFieldKey,
                                               paymentInfoRequest.ValueFieldKey);
                                return await Task.FromResult(new PaymentResponse { Amount = paymentResult.Amount, IdentityId = paymentResult.IdentityId });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetPaymentInfo, billableObjectNumber:{paymentInfoRequest.BillableObjectNumber}, billableObjectTypeKey:{paymentInfoRequest.BillableObjectTypeKey}, lookupNumberFieldKey:{paymentInfoRequest.LookupNumberFieldKey}");
            }

            return null;
        }
        public async Task<SendPaymentLinkToUserResponse> SendPaymentLinkToUser(SendPaymentLinkToUserRequest sendPaymentLinkToUserRequest)
        {
            SendPaymentLinkToUserResponse response = new SendPaymentLinkToUserResponse();
            response.Message = string.Empty;
            try
            {
                var paymentLinkInfo = new PaymentLinkInfo()
                {
                    IdentityId = new Guid(sendPaymentLinkToUserRequest.PaymentInfo.IdentityId),
                    Amount = sendPaymentLinkToUserRequest.PaymentInfo.Amount,
                    ExpireAfterDays = 7,
                    Description = string.Empty,
                    MoneyAccountUserKey = sendPaymentLinkToUserRequest.MoneyAccountUserKey,
                    MobilePhoneNumber = sendPaymentLinkToUserRequest.MobileNumber,
                    //PaymentTypeUserKey=
                };
                using (var epayChannel = CreateEpayClient())
                {
                    var paymentLinkInfoResult = epayChannel.CreatePaymentLink(_username, _password, paymentLinkInfo);
                    _logger.LogDebug("SendPaymentLinkToUser, paymentLinkInfoResult:{@paymentLinkInfoResult}", paymentLinkInfoResult);
                    if (paymentLinkInfoResult.Success)
                    {
                        response.IsSuccess = true;
                        return await Task.FromResult(response);
                    }
                    else
                    {
                        response.IsSuccess = false;
                        response.Message = paymentLinkInfoResult.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                _logger.LogError(ex, "Error in SendPaymentLinkToUser. paymentInfo:{@paymentInfo}, mobileNumber:{@mobileNumber}, moneyAccountUserKey{@moneyAccountUserKey}", sendPaymentLinkToUserRequest.PaymentInfo, sendPaymentLinkToUserRequest.MobileNumber, sendPaymentLinkToUserRequest.MoneyAccountUserKey);
            }
            response.IsSuccess = false;
            return await Task.FromResult(response);
        }
        public async Task<AuthenticatedIdentityResponse> AuthenticIdentityByCustomerNumberAndTelephonyPassword(AuthenticateIdentityRequest userInfoByIdentityRequest)
        {
            try
            {
                using (var identityChannel = CreateIdentityClient())
                {
                    var result = identityChannel.SearchIdentity(_username, _password, string.Empty,
                        $"CustomerNumber==\"{userInfoByIdentityRequest.CustomerNumber}\"");
                    if (result.Success)
                    {
                        if (result.IdentityInfoList.Length == 0)
                        {
                            _logger.LogDebug($"GetIdentityByCustomerNumber, SearchIdentity result is success but identityInfoList is empty." +
                                $" {nameof(userInfoByIdentityRequest.CustomerNumber)}:{userInfoByIdentityRequest.CustomerNumber}");
                            return null;
                        }
                        else
                        {

                            using (var userChannel = CreateUserClient())
                            {
                                var userInfo = userChannel.GetUserByIdentityId(_username, _password, result.IdentityInfo.CrmId.Value);
                                if (userInfo.TelephonyPassword == userInfoByIdentityRequest.TelephonyPassword)
                                {
                                    return new AuthenticatedIdentityResponse { CustomerNumber = userInfoByIdentityRequest.CustomerNumber, Id = result.IdentityInfo.CrmId.ToStringSafe(), NickName = result.IdentityInfo.NickName };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserInfoByIdentityInfo. CustomerNumber: {CustomerNumber}", userInfoByIdentityRequest.CustomerNumber);
            }

            _logger.LogDebug("GetUserInfoByIdentityInfo, GetUserByCustomerNumber result is null. {CustomerNumber}", userInfoByIdentityRequest.CustomerNumber);
            return null;
        }
        public void Dispose()
        {

        }

        public Task<SubmitQueueOperatorVotingResponse> SubmitQueueOperatorVoting(SubmitQueueOperatorVotingRequest submitQueueOperatorVotingRequest)
        {
            return Task.FromResult(new SubmitQueueOperatorVotingResponse
            {
                Id = "0"
            });
        }

        public Task<SubmitVotingResponse> SubmitVoting(SubmitVotingRequest submitVotingRequest)
        {

            return Task.FromResult(new SubmitVotingResponse
            {
                Id = "0"
            });
        }
    }
}