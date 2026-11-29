using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using Refit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.REST
{
    public interface ILookupSourceApiRestClient
    {
        [Get("/financial/moneyAccounts")]
        Task<List<MoneyAccountResponse>> GetMoneyAccounts();
        [Get("/financial/billableObjectTypes")]
        Task<List<CrmObjectTypeResponse>> GetBillableObjectTypes();
        [Get("/financial/billableObjectTypeProps")]
        Task<BillableObjectTypePropsResponse> GetBillableObjectTypeProps([Query] BillableObjectTypePropsRequest billableObjectTypePropsRequest);
        [Get("/financial/paymentInfo")]
        Task<PaymentResponse> GetPaymentInfo([Query] PaymentInfoRequest paymentInfoRequest);
        [Post("/financial/sendPaymentLinkToUser")]
        Task<SendPaymentLinkToUserResponse> SendPaymentLinkToUser([Body] SendPaymentLinkToUserRequest sendPaymentLinkToUserRequest);

        [Get("/user/cardtable")]
        Task<CardtableResponse> GetCardtable([Query] CardtableRequest cardtableRequest);
        [Get("/user/defaultExtension")]
        Task<UserExtensionResponse> GetUserDefaultExtension([Query] UserExtensionRequest userExtensionRequest);
        [Get("/user/AuthenticIdentityByCustomerNumberAndTelephonyPassword")]
        Task<AuthenticatedIdentityResponse> AuthenticIdentityByCustomerNumberAndTelephonyPassword([Body] AuthenticateIdentityRequest userInfoByIdentityRequest);
        [Get("/user/userExtensions")]
        Task<List<UserExtensionResponse>> GetUserExtensions([Query] UserExtensionRequest userExtenstionsRequest);
        [Get("/user/userManagerExtension")]
        Task<UserExtensionResponse> GetUserManagerExtension([Query] UserManagerByExtensionRequest userManagerByExtensionRequest);


        [Get("/identity/findByCustomerInfo")]
        Task<IdentityResponse> GetIdentityByCustomerInfo([Query] CustomerRequest customerRequest);
        [Get("/identity/findByPhoneNumber")]
        Task<IdentityResponse> GetIdentityByPhoneNumber([Query] IdentityByPhoneNumberRequest identityByPhoneNumberRequest);
        [Get("/identity/findByCustomerNumber")]
        Task<IdentityResponse> GetIdentityByCustomerNumber([Query] IdentityByCustomerNumberRequest identityByCustomerNumberRequest);
        [Get("/identity/balance")]
        Task<IdentityBalanceResponse> GetIdentityBalance([Query] CustomerRequest customerRequest);


        [Post("/invoice/salesInvoice")]
        Task<CreateInvoiceResponse> CreateInvoice([Body] CreateSalesInvoiceRequest createSalesInvoiceRequest);



        [Get("/contract/identityContractStatus")]
        Task<IdentityContractStatusResponse> GetIdentityContractStatus([Query] IdentityContractStatusRequest identityHasValidContractRequest);



        [Post("/voting/queueOperatorVoting")]
        Task<SubmitQueueOperatorVotingResponse> SubmitQueueOperatorVoting([Body] SubmitQueueOperatorVotingRequest submitQueueOperatorVotingRequest);
        [Post("/voting/voting")]
        Task<SubmitVotingResponse> SubmitVoting([Body] SubmitVotingRequest submitVotingRequest);
    }
}