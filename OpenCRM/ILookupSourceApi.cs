using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM
{
    public interface ILookupSourceApi : ICallStoreApi
    {
        Task<IdentityResponse> GetIdentityByCustomerInfo(CustomerRequest customerRequest);
        Task<IdentityResponse> GetIdentityByPhoneNumber(IdentityByPhoneNumberRequest identityByPhoneNumberRequest);
        Task<IdentityResponse> GetIdentityByCustomerNumber(IdentityByCustomerNumberRequest identityByCustomerNumberRequest);

        Task<IdentityContractStatusResponse> GetIdentityContractStatus(IdentityContractStatusRequest identityHasValidContractRequest);

        Task<AuthenticatedIdentityResponse> AuthenticIdentityByCustomerNumberAndTelephonyPassword(AuthenticateIdentityRequest userInfoByIdentityRequest);
        Task<List<UserExtensionResponse>> GetUserExtensions(UserExtensionRequest userExtensionRequest);
        Task<UserExtensionResponse> GetUserDefaultExtension(UserExtensionRequest userExtensionRequest);
        Task<UserExtensionResponse> GetUserManagerExtension(UserManagerByExtensionRequest userManagerByExtensionRequest);
        Task<IdentityBalanceResponse> GetIdentityBalance(CustomerRequest customerRequest);

        Task<CardtableResponse> GetCardtable(CardtableRequest cardtableRequest);

        Task<List<CrmObjectTypeResponse>> GetBillableObjectTypes();
        Task<List<MoneyAccountResponse>> GetMoneyAccounts();

        Task<CreateInvoiceResponse> CreateInvoice(CreateSalesInvoiceRequest createSalesInvoiceRequest);
        Task<BillableObjectTypePropsResponse> GetBillableObjectTypeProps(BillableObjectTypePropsRequest billableObjectTypePropsRequest);
        Task<PaymentResponse> GetPaymentInfo(PaymentInfoRequest paymentInfoRequest);
        Task<SendPaymentLinkToUserResponse> SendPaymentLinkToUser(SendPaymentLinkToUserRequest sendPaymentLinkToUserRequest);

        Task<SubmitQueueOperatorVotingResponse> SubmitQueueOperatorVoting(SubmitQueueOperatorVotingRequest submitQueueOperatorVotingRequest);
        Task<SubmitVotingResponse> SubmitVoting(SubmitVotingRequest submitVotingRequest);
    }
}