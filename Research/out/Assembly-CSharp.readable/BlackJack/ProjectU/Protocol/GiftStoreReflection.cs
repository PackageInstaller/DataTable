using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GiftStoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GiftStoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9HaWZ0U3RvcmUucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIjcKE0dpZnRTdG9yZUl0ZW1CdXlSZXES\r\n            CgoCSWQYASABKAUSFAoMQ3VzdG9tUGFyYW1zGAIgASgJIlsKE0dpZnRTdG9y\r\n            ZUl0ZW1CdXlBY2sSDgoGUmVzdWx0GAEgASgFEgoKAklkGAIgASgFEhQKDEN1\r\n            c3RvbVBhcmFtcxgDIAEoCRISCgpJbnN0YW5jZUlkGAQgASgDIqECChdHaWZ0\r\n            U3RvcmVEZWxpdmVySXRlbU50ZhIOCgZJdGVtSWQYASABKAUSEQoJQm91Z2h0\r\n            TnVtGAIgASgFEhcKD05leHRSZWZyZXNoVGltZRgDIAEoAxJBCgxDaGFuZ2Vk\r\n            SXRlbXMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmFnSXRlbUluZm8SDwoHT3JkZXJJZBgFIAEoCRIWCg5Jc0NvbXBlbnNhdGlv\r\n            bhgGIAEoCBIYChBSZWNoYXJnZU1vbmV5TnVtGAcgASgFEhwKFE1vbnRoQ2Fy\r\n            ZEV4cGlyZWRUaW1lGAggASgDEhIKCkJvdWdodFRpbWUYCSABKAMSEgoKVm91\r\n            Y2hlck51bRgKIAEoBSIjChVHaWZ0U3RvcmVDYW5jZWxCdXlSZXESCgoCSWQY\r\n            ASABKAUiMwoVR2lmdFN0b3JlQ2FuY2VsQnV5QWNrEg4KBlJlc3VsdBgBIAEo\r\n            BRIKCgJJZBgCIAEoBSIgChJQdWxsT3JkZXJSZXdhcmRSZXESCgoCSWQYASAB\r\n            KAkibQoSUHVsbE9yZGVyUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRIKCgJJ\r\n            ZBgCIAEoCRI7CgZSZXdhcmQYAyABKAsyKy5CbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2wuUHJvT3JkZXJSZXdhcmQiJgoYR2lmdFN0b3JlSXRlbUV4Y2hh\r\n            bmdlUmVxEgoKAklkGAEgASgFIpcBChhHaWZ0U3RvcmVJdGVtRXhjaGFuZ2VB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEgoKAklkGAIgASgFEkEKDENoYW5nZWRJdGVt\r\n            cxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJ\r\n            dGVtSW5mbxIcChRNb250aENhcmRFeHBpcmVkVGltZRgEIAEoA2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[9]
		{
			new GeneratedClrTypeInfo(typeof(GiftStoreItemBuyReq), GiftStoreItemBuyReq.Parser, new string[2] { "Id", "CustomParams" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreItemBuyAck), GiftStoreItemBuyAck.Parser, new string[4] { "Result", "Id", "CustomParams", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreDeliverItemNtf), GiftStoreDeliverItemNtf.Parser, new string[10] { "ItemId", "BoughtNum", "NextRefreshTime", "ChangedItems", "OrderId", "IsCompensation", "RechargeMoneyNum", "MonthCardExpiredTime", "BoughtTime", "VoucherNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreCancelBuyReq), GiftStoreCancelBuyReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreCancelBuyAck), GiftStoreCancelBuyAck.Parser, new string[2] { "Result", "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PullOrderRewardReq), PullOrderRewardReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PullOrderRewardAck), PullOrderRewardAck.Parser, new string[3] { "Result", "Id", "Reward" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreItemExchangeReq), GiftStoreItemExchangeReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftStoreItemExchangeAck), GiftStoreItemExchangeAck.Parser, new string[4] { "Result", "Id", "ChangedItems", "MonthCardExpiredTime" }, null, null, null)
		}));
	}
}
