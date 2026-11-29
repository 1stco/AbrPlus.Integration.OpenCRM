using AbrPlus.Integration.OpenCRM.Client.PayamGostar.Mapper;
using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using Microsoft.Extensions.Logging;
using Payamgostar.Client;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.PayamGostar
{
    public class CallStoreApiPayamGostarClient : ICallStoreApiClient
    {
        public virtual string CallStoreId { get; }
        public virtual string CallStoreName { get; }

        private readonly PayamgostarClient _payamgostarClient;
        private readonly string _host;

        public CallStoreApiPayamGostarClient(string callStoreId, string callStoreName, string host, string username, string password, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _host = host;
            _payamgostarClient = new PayamgostarClient(host, new BasicAuthorize { UserName = username, Password = password }, loggerFactory);
        }
        public CallStoreApiPayamGostarClient(string callStoreId, string callStoreName, string host, BasicAuthorize basicAuthorize, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _host = host;
            _payamgostarClient = new PayamgostarClient(host, basicAuthorize, loggerFactory);
        }
        public CallStoreApiPayamGostarClient(string callStoreId, string callStoreName, string host, PasswordFlowAutorize passwordFlowAutorize, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _host = host;
            _payamgostarClient = new PayamgostarClient(host, passwordFlowAutorize, loggerFactory);
        }
        public CallStoreApiPayamGostarClient(string callStoreId, string callStoreName, string host, BearerAuthorize bearerAuthorize, ILoggerFactory loggerFactory)
        {
            CallStoreId = callStoreId;
            CallStoreName = callStoreName;
            _host = host;
            _payamgostarClient = new PayamgostarClient(host, bearerAuthorize, loggerFactory);
        }
        public async Task<CallCreateResponse> CallCreated(CallCreateRequest callCreateRequest)
        {
            try
            {

                return (await _payamgostarClient.Telephony.TelephonySystemCallClientApi.TelephonySystemCall_CallCreateAsync(callCreateRequest.ToVm())).ToResponse();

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
                return (await _payamgostarClient.Telephony.TelephonySystemCallClientApi.TelephonySystemCall_CallUpdateAsync(callUpdateRequest.ToVm())).ToResponse();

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
                return (await _payamgostarClient.Telephony.TelephonySystemCallChannelClientApi.TelephonySystemCallChannel_CreateAsync(callChannelCreateRequest.ToVm())).ToResponse();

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
                await _payamgostarClient.Telephony.TelephonySystemCallChannelClientApi.TelephonySystemCallChannel_UpdateAsync(callChannelUpdateRequest.ToVm());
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
                await _payamgostarClient.Telephony.TelephonySystemCallClientApi.TelephonySystemCall_CallMergeAsync(mergeCallRequest.ToVm());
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
                return await _payamgostarClient.General.IdentityApiClientApi.IdentityApi_GetCallerIdNameAsync(phoneNumber);
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }

        public Task<string> GetProfileViewUrl(string profileId)
        {
            return Task.FromResult($"{_host.TrimEnd('/')}/_SiteCommon/Handler/IdentityFinder.ashx?Id={profileId}&DialogView=true");
        }

        public Task<string> GetNewProfileUrl(string phoneNumber)
        {
            return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Directory/Person/EditPerson.aspx?DialogView=True&TypeIndex=Identity&PhoneNumber={phoneNumber}");
        }

        public Task<string> GetAddToExistingProfileUrl(string phoneNumber)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> GetNewCrmObjectUrl(CrmObjectUrlRequest crmObjectUrlRequest)
        {

            switch (crmObjectUrlRequest.CrmObjectType)
            {
                case Enums.CrmObjectTypes.Opportunity:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditOpportunity.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Task:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditTask.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PhoneLog:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditPhoneLog.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.BusinessNote:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditBusinessNote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Invoice:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.File:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/CRM/CRMObject/EditFile.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Quote:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditQuote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Receipt:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditReceipt.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Appointment:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditAppointment.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Contract:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditContract.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Form:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditForm.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Ticket:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditTicket.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PurchaseInvoice:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditPurchaseInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ReturnPurchaseInvoice:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditReturnPurchaseInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ReturnSaleInvoice:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditReturnSaleInvoice.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.PurchaseQuote:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditPurchaseQuote.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.EnterInventoryTransaction:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Inventory/EditInputTransaction.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.ExitInventoryTransaction:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Inventory/EditOutputTransaction.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.InitialStockInventoryTransaction:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Inventory/EnterInitialInventoryStocks.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.DisposeInventoryTransaction:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Inventory/DisposeInventoryStocks.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Payment:
                    return Task.FromResult($"{_host.TrimEnd('/')}/MyFirst/Crm/CrmObject/EditPayment.aspx?DialogView=True&IdentityId={crmObjectUrlRequest.ProfileId}");
                case Enums.CrmObjectTypes.Journey:
                case Enums.CrmObjectTypes.Order:
                case Enums.CrmObjectTypes.PurchaseOrder:
                case Enums.CrmObjectTypes.ProductItem:
                case Enums.CrmObjectTypes.Project:
                case Enums.CrmObjectTypes.Message:
                case Enums.CrmObjectTypes.Document:
                case Enums.CrmObjectTypes.Identity:
                default:
                    return Task.FromResult($"{_host.TrimEnd('/')}/Error/NotFound.aspx");

            }
        }
    }
}
