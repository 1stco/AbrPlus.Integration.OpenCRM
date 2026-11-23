using AbrPlus.Integration.OpenCRM.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbrPlus.Integration.OpenCRM.Requests
{
    public class CrmObjectUrlRequest
    {
        public CrmObjectTypes CrmObjectType { get; set; }
        public string ProfileId { get; set; }
    }
}
