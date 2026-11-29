using AbrPlus.Integration.OpenCRM.Responses;
using PgIdentityService;
using SeptaKit.Extensions;
using System.Linq;

namespace AbrPlus.Integration.OpenCRM.Client.AbrPlus.Helper
{
    public static class Mappers
    {
        public static IdentityResponse ToDto(this IdentityInfo identityInfo)
        {
            var toReturn = new IdentityResponse()
            {
                Balance = identityInfo.Balance,
                Classification = identityInfo.Classification,
                ColorName = identityInfo.ColorName,
                CustomerDate = identityInfo.CustomerDate,
                CustomerNumber = identityInfo.CustomerNumber,
                DontEmail = identityInfo.DontEmail,
                DontFax = identityInfo.DontFax,
                DontPhoneCall = identityInfo.DontPhoneCall,
                DontSms = identityInfo.DontSms,
                DontSocialSms = identityInfo.DontSocialSms,
                Emails = identityInfo.Emails,
                IdentityType = identityInfo.IdentityType,
                NickName = identityInfo.NickName,
                OtherUsername = identityInfo.OtherUsername,
                SaleUsername = identityInfo.SaleUsername,
                SourceType = identityInfo.SourceType,
                SupportUsername = identityInfo.SupportUsername,
                Website = identityInfo.Website,
                CreateDate = identityInfo.CreatDate,
                Id = identityInfo.CrmId.ToStringSafe(),
                CrmObjectTypeCode = identityInfo.CrmObjectTypeCode,
                CrmObjectTypeIndex = identityInfo.CrmObjectTypeIndex,
                CrmObjectTypeName = identityInfo.CrmObjectTypeName,
                ModifyDate = identityInfo.ModifyDate,
                ParentCrmObjectId = identityInfo.ParentCrmObjectId.ToStringSafe(),
                AddressContacts = identityInfo.AddressContacts.Select(ac => ac.ToDto()).ToArray(),
                Categories = identityInfo.Categories.Select(c => c.ToDto()).ToArray(),
                PhoneContacts = identityInfo.PhoneContacts.Select(ac => ac.ToDto()).ToArray(),
                ExtendedProperties = identityInfo.ExtendedProperties.Select(exp => exp.ToDto()).ToArray(),
            };
            return toReturn;
        }
        public static IdentityContactAddressResponse ToDto(this IdentityContactAddress identityContactAddress)
        {
            var toReturn = new IdentityContactAddressResponse
            {
                Id = identityContactAddress.Id.ToString(),
                RefId = identityContactAddress.RefId,
                Address = identityContactAddress.Address,
                AddressType = identityContactAddress.AddressType,
                AreaCode = identityContactAddress.AreaCode,
                City = identityContactAddress.City,
                Country = identityContactAddress.Country,
                State = identityContactAddress.State,
                ZipBox = identityContactAddress.ZipBox,
                ZipCode = identityContactAddress.ZipCode,
                IsDefault = identityContactAddress.IsDefault,
                IsDeleted = identityContactAddress.IsDeleted,
            };
            return toReturn;
        }
        public static CategoryInfoResponse ToDto(this CategoryInfo categoryInfo)
        {
            var toReturn = new CategoryInfoResponse
            {
                Id = categoryInfo.Id.ToString(),
                IdentityId = categoryInfo.IdentityId.ToString(),
                Name = categoryInfo.Name,
                IsDeleted = categoryInfo.IsDeleted,
                Key = categoryInfo.Key,
                Type = categoryInfo.Type,
            };
            return toReturn;
        }
        public static CrmObjectExtendedPropertyResponse ToDto(this BaseCrmObjectExtendedPropertyInfo categoryInfo)
        {
            var toReturn = new CrmObjectExtendedPropertyResponse
            {
                Key = categoryInfo.UserKey,
                Name = categoryInfo.Name,
                Value = categoryInfo.Value
            };
            return toReturn;
        }

        public static IdentityContactPhoneResponse ToDto(this IdentityContactPhone identityContactPhone)
        {
            var toReturn = new IdentityContactPhoneResponse
            {
                Id = identityContactPhone.Id.ToString(),
                RefId = identityContactPhone.RefId,
                IsDefault = identityContactPhone.IsDefault,
                IsDeleted = identityContactPhone.IsDeleted,
                ContinuedNumber = identityContactPhone.ContinuedNumber,
                Extension = identityContactPhone.Extension,
                PhoneNumber = identityContactPhone.PhoneNumber,
                PhoneType = identityContactPhone.PhoneType,
            };
            return toReturn;
        }
    }
}
