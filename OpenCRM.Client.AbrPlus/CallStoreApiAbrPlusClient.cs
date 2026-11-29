using AbrPlus.Integration.OpenCRM.Client.AbrPlus.Mapper;
using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using AbrPlus.Platform.Client;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.AbrPlus
{
    public class CallStoreApiAbrPlusClient : ICallStoreApiClient
    {
        public virtual string CallStoreId { get; }
        public virtual string CallStoreName { get; }

        private readonly AbrPlusClient _abrPlusClient;
        private readonly string _baseUrl;

        public CallStoreApiAbrPlusClient(string callStoreId, string callStoreName, string baseUrl, PasswordFlowAutorize passwordFlow, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _baseUrl = baseUrl;
            _abrPlusClient = new AbrPlusClient(baseUrl, passwordFlow, loggerFactory);
        }
        public CallStoreApiAbrPlusClient(string callStoreId, string callStoreName, string baseUrl, BearerAuthorize auth, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _baseUrl = baseUrl;
            _abrPlusClient = new AbrPlusClient(baseUrl, auth, loggerFactory);
        }
        public CallStoreApiAbrPlusClient(string callStoreId, string callStoreName, string baseUrl, ApiKeyAuthorize auth, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _baseUrl = baseUrl;
            _abrPlusClient = new AbrPlusClient(baseUrl, auth, loggerFactory);
        }
        public CallStoreApiAbrPlusClient(string callStoreId, string callStoreName, string baseUrl, BasicAuthorize auth, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _baseUrl = baseUrl;
            _abrPlusClient = new AbrPlusClient(baseUrl, auth, loggerFactory);
        }
        public async Task<CallCreateResponse> CallCreated(CallCreateRequest callCreateRequest)
        {
            try
            {

                return (await _abrPlusClient.Call.ExternalTelephonySystemClientApi.CreateCallAsync(callCreateRequest.ToVm())).ToResponse();

            }
            catch (System.Exception ex)
            {

                throw;
            }
        }
        public async Task<CallUpdateResponse> CallUpdated(CallUpdateRequest callUpdateRequest)
        {
            try
            {
                return (await _abrPlusClient.Call.ExternalTelephonySystemClientApi.UpdateCallAsync(callUpdateRequest.ToVm())).ToResponse();

            }
            catch (System.Exception ex)
            {

                throw;
            }
        }
        public async Task<CallChannelCreateResponse> CallChannelCreated(CallChannelCreateRequest callChannelCreateRequest)
        {

            try
            {
                return (await _abrPlusClient.Call.ExternalTelephonySystemClientApi.CreateChannelAsync(callChannelCreateRequest.ToVm())).ToResponse();

            }
            catch (System.Exception ex)
            {

                throw;
            }
        }
        public async Task<CallChannelUpdateResponse> CallChannelUpdated(CallChannelUpdateRequest callChannelUpdateRequest)
        {
            try
            {
                await _abrPlusClient.Call.ExternalTelephonySystemClientApi.UpdateChannelAsync(callChannelUpdateRequest.ToVm());
                return new CallChannelUpdateResponse()
                {
                    CallChannelId = callChannelUpdateRequest.ChannelId,
                };
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }
        public async Task<MergeCallResponse> MergeCall(MergeCallRequest mergeCallRequest)
        {
            try
            {
                await _abrPlusClient.Call.ExternalTelephonySystemClientApi.MergeCallAsync(mergeCallRequest.ToVm());
                return new MergeCallResponse()
                {
                    Merged = true
                };
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }

        public async Task<string> GetCallerIdName(string phoneNumber)
        {
            try
            {
                return await _abrPlusClient.General.IdentityApiClientApi.IdentityApi_GetCallerIdNameAsync(phoneNumber);
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }

        public Task<string> GetProfileViewUrl(string profileId)
        {
            return Task.FromResult($"{_baseUrl.TrimEnd('/')}/_SiteCommon/Handler/IdentityFinder.ashx?Id={profileId}&DialogView=true");
        }

        public Task<string> GetNewProfileUrl(string phoneNumber)
        {
            return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Directory/Person/AddPerson.aspx?DialogView=True&TypeIndex=Identity&PhoneNumber={phoneNumber}");
        }

        public Task<string> GetAddToExistingProfileUrl(string phoneNumber)
        {
            return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Directory/Identity/AddToExisting.aspx?DialogView=True&TypeIndex=Identity&PhoneNumber={phoneNumber}");
        }
        public Task<string> GetNewCrmObjectUrl(CrmObjectUrlRequest crmObjectUrlRequest)
        {
            switch (crmObjectUrlRequest.CrmObjectType)
            {
                case Enums.CrmObjectTypes.Opportunity:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddOpportunity.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Task:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddTask.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PhoneLog:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddPhoneLog.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.BusinessNote:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddBusinessNote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Invoice:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.File:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/CRM/CRMObject/AddFile.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Quote:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddQuote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Receipt:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddReceipt.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Appointment:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddAppointment.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Contract:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddContract.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Form:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddForm.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Ticket:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddTicket.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PurchaseInvoice:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddPurchaseInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ReturnPurchaseInvoice:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddReturnPurchaseInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ReturnSaleInvoice:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddReturnSaleInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PurchaseQuote:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddPurchaseQuote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.EnterInventoryTransaction:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Inventory/AddInputTransaction.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ExitInventoryTransaction:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Inventory/AddOutputTransaction.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.InitialStockInventoryTransaction:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Inventory/AddEnterInitialInventoryStocks.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.DisposeInventoryTransaction:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Inventory/DisposeInventoryStocks.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Payment:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/Crm/CrmObject/AddPayment.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Journey:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/MyFirst/CRM/CRMObject/AddJourney.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Order:
                case Enums.CrmObjectTypes.PurchaseOrder:
                case Enums.CrmObjectTypes.ProductItem:
                case Enums.CrmObjectTypes.Project:
                case Enums.CrmObjectTypes.Message:
                case Enums.CrmObjectTypes.Document:
                case Enums.CrmObjectTypes.Identity:
                default:
                    return Task.FromResult($"{_baseUrl.TrimEnd('/')}/Error/NotFound.aspx");

            }
        }
    }
}
