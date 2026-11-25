using AbrPlus.Integration.OpenCRM.Enums;
using System;

namespace AbrPlus.Integration.OpenCRM.Responses
{
    public class CardtableItemResponse
    {
        public string Subject { get; set; }
        public string CrmObjectId { get; set; }
        public string CrmObjectTypeName { get; set; }
        public string ProcessInstanceType { get; set; }
        public string ProfileId { get; set; }
        public string ProfileNickName { get; set; }
        public string HolderName { get; set; }
        public string StageName { get; set; }
        public string StageKey { get; set; }
        public DateTime? EnterCardtableDate { get; set; }
    }
}
