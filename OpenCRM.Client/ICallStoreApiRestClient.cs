using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using Refit;
using System.Threading.Tasks;

namespace AbrPlus.Integration.OpenCRM.Client.REST
{
    public interface ICallStoreApiRestClient
    {
        [Post("/call/CallCreated")]
        Task<CallCreateResponse> CallCreated([Body] CallCreateRequest callCreateRequest);

        [Post("/call/CallUpdated")]
        Task<CallUpdateResponse> CallUpdated([Body] CallUpdateRequest callUpdateRequest);

        [Post("/call/CallChannelCreated")]
        Task<CallChannelCreateResponse> CallChannelCreated([Body] CallChannelCreateRequest callChannelCreateRequest);

        [Post("/call/CallChannelUpdated")]
        Task<CallChannelUpdateResponse> CallChannelUpdated([Body] CallChannelUpdateRequest callChannelUpdateRequest);

        [Post("/call/MergeCall")]
        Task<MergeCallResponse> MergeCall([Body] MergeCallRequest mergeCallRequest);

        [Get("/call/callerIdName")]
        Task<string> GetCallerIdName(string phoneNumber);

        [Get("/call/GetProfileViewUrl")]
        Task<string> GetProfileViewUrl(string profileId);

        [Get("/call/GetNewProfileUrl")]
        Task<string> GetNewProfileUrl(string phoneNumber);

        [Get("/call/GetAddToExistingProfileUrl")]
        Task<string> GetAddToExistingProfileUrl(string phoneNumber);

        [Get("/call/GetNewCrmObjectUrl")]
        Task<string> GetNewCrmObjectUrl(CrmObjectUrlRequest crmObjectUrlRequest);
    }
}
