//using AbrPlus.Platform.Client;

using AbrPlus.Integration.OpenCRM.Requests;
using AbrPlus.Integration.OpenCRM.Responses;
using AbrPlus.Platform.Client.Call;
using AbrPlus.Platform.Client.CrmObject;
using SeptaKit.Extensions;
using System;
using System.Linq;
using General = AbrPlus.Platform.Client.General;

namespace AbrPlus.Integration.OpenCRM.Client.AbrPlus.Mapper
{
    public static class CallMapper
    {
        public static T ParseEnum<T>(this string oldType)
        {
            return (T)Enum.Parse(typeof(T), oldType.ToString(), true);
        }

        public static CreateCallRequestVm ToVm(this CallCreateRequest request)
        {
            return new CreateCallRequestVm()
            {
                InitChannelPeerName = request.InitCallChannelPeerName,
                InitChannelPeerType = request.InitCallChannelPeerType.ToString().ParseEnum<PeerType>(), //(PeerType)Enum.Parse(typeof(PeerType),request.InitCallChannelPeerType.ToString()), //(PeerType)request.InitCallChannelPeerType,
                InitChannelSourceId = request.RefInitCallChannelId,
                IsLive = request.IsLive,
                PhoneCallType = request.CallType.ToString().ParseEnum<CallType>(),
                PhoneNumber = request.Number,
                SourceId = request.RefCallId,
                StartDate = request.Date,
                TsKey = request.TsKey,
            };
        }

        public static CallCreateResponse ToResponse(this CreateCallResponseVm vm)
        {
            return new CallCreateResponse()
            {
                CallId = vm.CallId.ToString(),
                IdentityId = vm.IdentityId?.ToString(),
                IdentityName = vm.IdentityNickName,
                InitCallChannelId = vm.InitChannelId.ToString(),
            };
        }

        public static UpdateCallRequestVm ToVm(this CallUpdateRequest request)
        {
            var callId = request.CallId.ToLong();
            if (callId == null)
            {
                throw new System.Exception("callId is invalid");
            }
            return new UpdateCallRequestVm()
            {
                TsKey = request.TsKey,
                CallId = callId.Value,
                PhoneNumber = request.Number,
                CallTypeIndex = request.CallType.ToString().ParseEnum<CallType>(),
                IdentityId = request.IdentityId?.ToGuid(),
                IsLive = request.IsLive,
                EndDate = request.Date,
            };
        }

        public static CallUpdateResponse ToResponse(this UpdateCallResponseVm vm)
        {
            return new CallUpdateResponse()
            {
                IdentityId = vm.IdentityId?.ToString(),
                IdentityName = vm.IdentityNickName,
            };
        }

        public static CallChannelCreateRequestVm ToVm(this CallChannelCreateRequest request)
        {
            var callId = request.CallId.ToLong();
            if (callId == null)
            {
                throw new System.Exception("callId is invalid");
            }

            return new CallChannelCreateRequestVm()
            {
                CallId = callId.Value,
                ChannelPeerName = request.PeerName,
                ChannelPeerTypeIndex = request.PeerType.ToString().ParseEnum<PeerType>(),
                ChannelSourceId = request.RefCallChannelId,
                ChannelStatus = request.ChannelState.ToString().ParseEnum<ChannelState>(),
                CreateDate = request.CreateDate,
                IsLive = request.IsLive,
                TsKey = request.TsKey,
            };
        }

        public static CallChannelCreateResponse ToResponse(this CallChannelCreateResponseVm vm)
        {
            return new CallChannelCreateResponse()
            {
                CallChannelId = vm.CallChannelId.ToString(),
            };
        }

        public static CallChannelUpdateRequestVm ToVm(this CallChannelUpdateRequest request)
        {
            var callChannelId = request.ChannelId.ToLong();
            if (callChannelId == null)
            {
                throw new System.Exception("callId is invalid");
            }
            return new CallChannelUpdateRequestVm()
            {
                CallChannelId = callChannelId.Value,
                ChannelStatus = request.ChannelState.ToString().ParseEnum<ChannelState>(),
                ChannelResponse = request.ChannelResponse.ToString().ParseEnum<ChannelResponse>(),
                ConnectDate = request.ConnectDate,
                HangupDate = request.HangupDate,
                IsLive = request.IsLive,
                RecordedFileName = request.RecordedFileName,
                ToChangePeerName = request.ToChangePeerName,
                ToChangePeerTypeIndex = request.ToChangePeerType?.ToString().ParseEnum<PeerType>(),
                TsKey = request.TsKey,
            };
        }

        public static MergeCallRequestVm ToVm(this MergeCallRequest request)
        {
            return new MergeCallRequestVm()
            {
                TsKey = request.TsKey,
                DestinationCallId = long.Parse(request.DestCallId),
                SourceCallId = long.Parse(request.SourceCallId),
            };
        }

        public static CustomerInfoResponse ToCustomerInfoResponse(this General.CustomerInfoResponseVM customer)
        {
            if (customer == null || customer.IdentityId == Guid.Empty)
                return null;

            return new CustomerInfoResponse
            {
                Id = customer.IdentityId.ToString(),
                CustomerNumber = customer.CustomerNo,
                NickName = customer.NickName
            };
        }

        public static IdentityResponse ToIdentityResponse(this General.IdentityFindVM identity)
        {
            if (identity == null)
                return null;

            return new IdentityResponse
            {
                Id = identity.CrmId.ToString(),
                CrmObjectTypeIndex = identity.CrmObjectTypeIndex,
                CrmObjectTypeCode = identity.CrmObjectTypeCode,
                CrmObjectTypeName = identity.CrmObjectTypeName?.Name,
                ParentCrmObjectId = identity.ParentCrmObjectId?.ToString(),
                CreateDate = identity.CreatDate.DateTime,
                ModifyDate = identity.ModifyDate.DateTime,
                Balance = identity.Balance,
                Classification = identity.Classification,
                ColorName = identity.ColorName,
                CustomerDate = identity.CustomerDate?.DateTime,
                CustomerNumber = identity.CustomerNumber,
                Emails = new[] { identity.Email, identity.AlternativeEmail }.Where(email => !string.IsNullOrEmpty(email)).ToArray(),
                IdentityType = identity.IdentityTypeName,
                NickName = identity.NickName,
                OtherUsername = identity.OtherUsername,
                SaleUsername = identity.SaleUsername,
                SourceType = identity.SourceTypeName,
                SupportUsername = identity.SupportUsername,
                Website = identity.Website,
                Categories = identity.Categories?.Select(category => new CategoryInfoResponse
                {
                    Id = category.Id.ToString(),
                    Key = category.Key,
                    Name = category.Name,
                    Type = category.Type,
                    IdentityId = identity.CrmId.ToString()
                }).ToArray() ?? Array.Empty<CategoryInfoResponse>(),
                PhoneContacts = identity.PhoneContacts?.Select(phone => new IdentityContactPhoneResponse
                {
                    Id = phone.Id.ToString(),
                    IsDefault = phone.Default,
                    ContinuedNumber = phone.ContinuedNumber,
                    Extension = phone.Extension,
                    PhoneNumber = phone.PhoneNumber,
                    PhoneType = phone.PhoneType
                }).ToArray() ?? Array.Empty<IdentityContactPhoneResponse>(),
                AddressContacts = identity.AddressContacts?.Select(address => new IdentityContactAddressResponse
                {
                    Id = address.Id.ToString(),
                    IsDefault = address.Default,
                    Address = address.Address,
                    AddressType = address.AddressType,
                    AreaCode = address.AreaCode,
                    City = address.City,
                    Country = address.Country,
                    State = address.State,
                    ZipBox = address.ZipBox,
                    ZipCode = address.ZipCode
                }).ToArray() ?? Array.Empty<IdentityContactAddressResponse>(),
                ExtendedProperties = identity.ExtendedProperties?.Select(property => new CrmObjectExtendedPropertyResponse
                {
                    Key = property.UserKey,
                    Value = property.Value
                }).ToArray() ?? Array.Empty<CrmObjectExtendedPropertyResponse>()
            };
        }

        public static IdentityResponse ToIdentityResponse(this General.IdentityVM identity)
        {
            if (identity == null)
                return null;

            return new IdentityResponse
            {
                Id = identity.CrmId.ToString(),
                CrmObjectTypeIndex = identity.CrmObjectTypeIndex,
                CrmObjectTypeCode = identity.CrmObjectTypeCode,
                CrmObjectTypeName = identity.CrmObjectTypeName?.Name,
                ParentCrmObjectId = identity.ParentCrmObjectId?.ToString(),
                CreateDate = identity.CreatDate.DateTime,
                ModifyDate = identity.ModifyDate.DateTime,
                Balance = identity.Balance,
                Classification = identity.Classification?.Name,
                ColorName = identity.ColorName?.Name,
                CustomerDate = identity.CustomerDate?.DateTime,
                CustomerNumber = identity.CustomerNumber,
                DontEmail = identity.DontEmail,
                DontFax = identity.DontFax,
                DontPhoneCall = identity.DontPhoneCall,
                DontSms = identity.DontSms,
                DontSocialSms = identity.DontSocialSms,
                Emails = new[] { identity.Email, identity.AlternativeEmail }.Where(email => !string.IsNullOrEmpty(email)).ToArray(),
                IdentityType = identity.IdentityTypeName?.Name,
                NickName = identity.NickName,
                OtherUsername = identity.OtherOperatorUsername?.Name,
                SaleUsername = identity.SaleOperatorUsername?.Name,
                SourceType = identity.SourceTypeName?.Name,
                SupportUsername = identity.SupportOperatorUsername?.Name,
                Website = identity.Website,
                Categories = identity.Categories?.Select(category => new CategoryInfoResponse
                {
                    Id = category.Id.ToString(),
                    Key = category.Key,
                    Name = category.Name,
                    Type = category.Type,
                    IdentityId = identity.CrmId.ToString()
                }).ToArray() ?? Array.Empty<CategoryInfoResponse>(),
                PhoneContacts = identity.PhoneContacts?.Select(phone => new IdentityContactPhoneResponse
                {
                    Id = phone.Id.ToString(),
                    IsDefault = phone.Default,
                    ContinuedNumber = phone.ContinuedNumber,
                    Extension = phone.Extension,
                    PhoneNumber = phone.PhoneNumber,
                    PhoneType = phone.PhoneType
                }).ToArray() ?? Array.Empty<IdentityContactPhoneResponse>(),
                AddressContacts = identity.AddressContacts?.Select(address => new IdentityContactAddressResponse
                {
                    Id = address.Id.ToString(),
                    IsDefault = address.Default,
                    Address = address.Address,
                    AddressType = address.AddressType,
                    AreaCode = address.AreaCode,
                    City = address.City,
                    Country = address.Country,
                    State = address.State,
                    ZipBox = address.ZipBox,
                    ZipCode = address.ZipCode
                }).ToArray() ?? Array.Empty<IdentityContactAddressResponse>(),
                ExtendedProperties = identity.ExtendedProperties?.Select(property => new CrmObjectExtendedPropertyResponse
                {
                    Key = property.UserKey,
                    Value = property.Value
                }).ToArray() ?? Array.Empty<CrmObjectExtendedPropertyResponse>()
            };
        }

        public static General.SalesInvoicePostRequestVM ToVm(this CreateSalesInvoiceRequest invoice)
        {
            return new General.SalesInvoicePostRequestVM
            {
                CrmObjectTypeCode = invoice.CrmObjectTypeCode,
                IdentityId = string.IsNullOrWhiteSpace(invoice.IdentityId) ? (Guid?)null : Guid.Parse(invoice.IdentityId),
                RefId = invoice.RefId,
                Description = invoice.Description,
                Subject = invoice.Subject,
                InvoiceDate = invoice.InvoiceDate,
                ExpireDate = invoice.ExpireDate,
                DetailsDiscount = invoice.Discount,
                Tax = invoice.Vat + invoice.Toll,
                TotalAdditional = invoice.AdditionalCosts,
                TotalValue = invoice.TotalValue,
                TotalDiscountPercent = invoice.TotalDiscountPercent,
                FinalValue = invoice.FinalValue,
                ExtendedProperties = invoice.ExtendedProperties?.Select(property => new General.CrmObjectExtendedPropertyPostRequestVM
                {
                    UserKey = property.Key,
                    Value = property.Value
                }).ToList(),
                Details = invoice.ProductDetails?.Select(detail => new General.InvoiceDetailVM
                {
                    ProductCode = detail.ProductCode,
                    ProductId = string.IsNullOrWhiteSpace(detail.ProductId) ? (Guid?)null : Guid.Parse(detail.ProductId),
                    ProductName = detail.ProductName,
                    IsService = detail.IsService,
                    BaseUnitPrice = detail.BaseUnitPrice,
                    FinalUnitPrice = detail.FinalUnitPrice,
                    Count = detail.Count,
                    ReturnedCount = detail.ReturnedCount,
                    TotalUnitPrice = detail.TotalUnitPrice,
                    TotalDiscount = detail.TotalDiscount,
                    TotalTax = detail.TotalVat + detail.TotalToll,
                    DiscountPercent = detail.DiscountPercent,
                    DetailDescription = detail.DetailDescription,
                    ProductUnitTypeName = detail.ProductUnitTypeName,
                    Serial = detail.Serial
                }).ToList()
            };
        }

        public static CardtableItemResponse ToCardtableItemResponse(this CardtableItemVM item, Guid identityId)
        {
            return new CardtableItemResponse
            {
                Subject = item.Subject,
                CrmObjectId = item.CrmObjectId.ToString(),
                CrmObjectTypeName = item.CrmObjectTypeName,
                ProcessInstanceType = item.ProcessInstanceType.ToString(),
                ProfileId = identityId.ToString(),
                HolderName = item.HolderName,
                StageName = item.StageName,
                StageKey = item.StageKey,
                EnterCardtableDate = item.EnterCardtableDate?.DateTime
            };
        }
    }
}
