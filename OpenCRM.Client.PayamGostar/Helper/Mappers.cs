using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using PgCrmObjectType;
using PgIdentityService;
using PgUserService;
using Septa.PayamGostarApiClient.CrmObject.ExtendedProperty;
using Septa.PayamGostarApiClient.Invoice.SalesInvoice;
using SeptaKit.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AbrPlus.Integration.OpenCRM.Client.PayamGostar.Helper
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

        public static UserExtensionResponse ToDto(this TelephonySystemExtensionInfo telephonySystemExtensionInfo)
        {
            var toReturn = new UserExtensionResponse
            {
                Extension = telephonySystemExtensionInfo.Name
            };
            return toReturn;
        }
        public static CardtableResponse ToDto(this CardtableResultInfo cardtableResult)
        {
            var toReturn = new CardtableResponse()
            {
                TotalItemsCount = cardtableResult.TotalItemsCount,
                CardtableItems = cardtableResult.CardtableItems.Select(cr => cr.ToDto()).ToArray(),
            };
            return toReturn;
        }
        public static CardtableItemResponse ToDto(this CardtableItemInfo cardtableItemInfo)
        {
            var toReturn = new CardtableItemResponse
            {
                CrmObjectId = cardtableItemInfo.CrmObjectId.ToString(),
                CrmObjectTypeName = cardtableItemInfo.CrmObjectType.ToStringSafe(),
                EnterCardtableDate = cardtableItemInfo.EnterCardtableDate,
                HolderName = cardtableItemInfo.HolderName,
                ProfileId = cardtableItemInfo.IdentityId.ToStringSafe(),
                ProfileNickName = cardtableItemInfo.IdentityNickName,
                StageKey = cardtableItemInfo.StateUserKey,
                StageName = cardtableItemInfo.StateName,
                Subject = cardtableItemInfo.Subject,
                ProcessInstanceType = cardtableItemInfo.ProcessInstanceType.ToStringSafe(),
            };
            return toReturn;
        }
        public static SalesInvoiceCreateModel ToSalesInvoiceCreateModel(this CreateSalesInvoiceRequest invoice)
        {
            var saleInvoiceCreate = new SalesInvoiceCreateModel
            {
                AdditionalCosts = invoice.AdditionalCosts,
                AssignedToUserName = string.Empty,
                CrmObjectTypeCode = invoice.CrmObjectTypeCode,
                Description = invoice.Description,
                Discount = invoice.Discount,
                DiscountPercent = invoice.DiscountPercent,
                ExpireDate = invoice.ExpireDate,
                FinalValue = invoice.FinalValue,
                IdentityId = invoice.IdentityId,
                InvoiceDate = invoice.InvoiceDate,
                RefId = invoice.RefId,
                Subject = invoice.Subject,
                Toll = invoice.Toll,
                TollPercent = Convert.ToInt32(invoice.TollPercent),
                TotalDiscountPercent = invoice.TotalDiscountPercent,
                TotalValue = invoice.TotalValue,
                Vat = invoice.Vat,
                VatPercent = Convert.ToInt32(invoice.VatPercent),
                Number = string.Empty,
                ParentCrmObjectId = string.Empty,
                PriceListName = string.Empty,
                RelatedQuoteId = string.Empty,
                StageId = string.Empty,
                Tags = new List<string>().ToArray(),
                ExtendedProperties = invoice.ExtendedProperties.Select(ep => new ExtendedPorpertyCreateModel()
                {
                    Name = ep.Name,
                    Value = ep.Value,
                    UserKey = ep.Key
                }).ToList(),
                Details = invoice.ProductDetails.Select(pd => new Septa.PayamGostarApiClient.Invoice.InvoiceDetailModel()
                {
                    BaseUnitPrice = pd.BaseUnitPrice,
                    Count = pd.Count,
                    DetailDescription = pd.DetailDescription,
                    DiscountPercent = pd.DiscountPercent,
                    FinalUnitPrice = pd.FinalUnitPrice,
                    InventoryCode = pd.InventoryCode,
                    InventoryName = pd.InventoryName,
                    IsService = pd.IsService,
                    ProductCode = pd.ProductCode,
                    ProductId = pd.ProductId,
                    ProductName = pd.ProductName,
                    ProductUnitTypeName = pd.ProductUnitTypeName,
                    ReturnedCount = pd.ReturnedCount,
                    Serial = pd.Serial,
                    TotalDiscount = pd.TotalDiscount,
                    TotalToll = pd.TotalToll,
                    TotalUnitPrice = pd.TotalUnitPrice,
                    TotalVat = pd.TotalVat
                }).ToList(),
            };
            return saleInvoiceCreate;
        }
    }
}
