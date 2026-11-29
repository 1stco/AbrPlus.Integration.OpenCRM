using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using Payamgostar.Client.Telephony;
using PgCrmObjectType;
using PgIdentityService;
using PgUserService;
using Septa.PayamGostarApiClient.CrmObject.ExtendedProperty;
using Septa.PayamGostarApiClient.Invoice.SalesInvoice;
using SeptaKit.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AbrPlus.Integration.OpenCRM.Client.PayamGostar.Mapper
{
    public static class Mappers
    {
        public static CallCreateModel ToVm(this CallCreateRequest request)
        {
            return new CallCreateModel()
            {
                InitChannelPeerName = request.InitCallChannelPeerName,
                InitChannelPeerTypeIndex = (Gp_TelephonySystemPeerType)request.InitCallChannelPeerType,
                InitChannelSourceId = request.RefInitCallChannelId,
                IsLive = request.IsLive,
                CallTypeIndex = (Gp_PhoneCallType)request.CallType,
                PhoneNumber = request.Number,
                SourceId = request.RefCallId,
                StartDate = request.Date,
                TsKey = request.TsKey,
            };
        }

        public static CallCreateResponse ToResponse(this CallCreateResult vm)
        {
            return new CallCreateResponse()
            {
                CallId = vm.CallId.ToString(),
                IdentityId = vm.IdentityId.ToStringSafe(),
                IdentityName = vm.IdentityNickName,
                InitCallChannelId = vm.InitChannelId.ToString(),
            };
        }

        public static CallUpdateModel ToVm(this CallUpdateRequest request)
        {
            var callId = request.CallId.ToLong();
            if (callId == null)
            {
                throw new System.Exception("callId is invalid");
            }
            return new CallUpdateModel()
            {
                //TsKey = request.TsKey,
                CallId = callId.Value,
                PhoneNumber = request.Number,
                CallTypeIndex = (Gp_PhoneCallType)request.CallType,
                IdentityId = request.IdentityId.ToGuid(),
                IsLive = request.IsLive,
                EndDate = request.Date,
            };
        }

        public static CallUpdateResponse ToResponse(this CallUpdateResult vm)
        {
            return new CallUpdateResponse()
            {
                IdentityId = vm.IdentityId.ToStringSafe(),
                IdentityName = vm.IdentityNickName,
            };
        }

        public static CallChannelCreateModel ToVm(this CallChannelCreateRequest request)
        {
            var callId = request.CallId.ToLong();
            if (callId == null)
            {
                throw new System.Exception("callId is invalid");
            }

            return new CallChannelCreateModel()
            {
                CallId = callId.Value,
                ChannelPeerName = request.PeerName,
                ChannelPeerTypeIndex = (Gp_TelephonySystemPeerType)request.PeerType,
                ChannelSourceId = request.RefCallChannelId,
                ChannelStatusIndex = (Gp_ChannelStatus)request.ChannelState,
                CreateDate = request.CreateDate,
                IsLive = request.IsLive,
                //TsKey = request.TsKey,
            };
        }

        public static CallChannelCreateResponse ToResponse(this CallChannelCreateResult vm)
        {
            return new CallChannelCreateResponse()
            {
                CallChannelId = vm.CallChannelId.ToString(),
            };
        }

        public static CallChannelUpdateModel ToVm(this CallChannelUpdateRequest request)
        {
            var callChannelId = request.ChannelId.ToLong();
            if (callChannelId == null)
            {
                throw new System.Exception("callId is invalid");
            }
            return new CallChannelUpdateModel()
            {
                CallChannelId = callChannelId.Value,
                ChannelStatusIndex = (Gp_ChannelStatus)request.ChannelState,
                ChannelResponseIndex = (Gp_ChannelResponse)request.ChannelResponse,
                ConnectDate = request.ConnectDate,
                HangupDate = request.HangupDate,
                IsLive = request.IsLive,
                RecordedFileName = request.RecordedFileName,
                ToChangePeerName = request.ToChangePeerName,
                ToChangePeerTypeIndex = (Gp_TelephonySystemPeerType?)request.ToChangePeerType,
                //TsKey = request.TsKey,
            };
        }

        public static CallMergeModel ToVm(this MergeCallRequest request)
        {
            return new CallMergeModel()
            {
                TsKey = request.TsKey,
                DestinationCallId = long.Parse(request.DestCallId),
                SourceCallId = long.Parse(request.SourceCallId),
            };
        }

        public static CustomerInfoResponse ToCustomerInfoResponse(this IdentityInfo vm)
        {
            return new CustomerInfoResponse()
            {
                CustomerNumber = vm.CustomerNumber,
                Id = vm.CrmId.ToString(),
                NickName = vm.NickName,
            };
        }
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
