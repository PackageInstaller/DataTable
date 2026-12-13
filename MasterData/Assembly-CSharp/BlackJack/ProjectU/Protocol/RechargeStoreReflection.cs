using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RechargeStoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RechargeStoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChNSZWNoYXJnZVN0b3JlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2waEkNvbW1vbkRlZmluZS5wcm90byKbAQobUmVjaGFyZ2VTdG9yZURl\r\n            bGl2ZXJJdGVtTnRmEg4KBkl0ZW1JZBgBIAEoBRIYChBSZWNoYXJnZU1vbmV5\r\n            TnVtGAIgASgFEkEKDENoYW5nZWRJdGVtcxgDIAMoCzIrLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxIPCgdPcmRlcklkGAQg\r\n            ASgJIiQKIlJlY2hhcmdlU3RvcmVSZXNldEZpcnN0UmVjaGFyZ2VOdGYikAEK\r\n            ElZvdWNoZXJSZWNoYXJnZVJlcRIXCg9aaUxvbmdWb3VjaGVySWQYASABKAkS\r\n            FAoMWmlMb25nSXRlbUlkGAIgASgJEhwKFFppTG9uZ0l0ZW1SZWdpc3Rlcklk\r\n            GAMgASgJEhQKDEN1c3RvbVBhcmFtcxgEIAEoCRIXCg9aaUxvbmdJdGVtUHJp\r\n            Y2UYBSABKAMigwEKElZvdWNoZXJSZWNoYXJnZUFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSFAoMWmlMb25nUmVzdWx0GAIgASgJEhcKD1ppTG9uZ1ZvdWNoZXJJZBgD\r\n            IAEoCRIUCgxDdXN0b21QYXJhbXMYBCABKAkSGAoQWmlsb25nVm91Y2hlck51\r\n            bRgFIAEoBSItChJWb3VjaGVyTnVtUXVlcnlSZXESFwoPWmlMb25nVm91Y2hl\r\n            cklkGAEgASgJIm0KElZvdWNoZXJOdW1RdWVyeUFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSFAoMWmlMb25nUmVzdWx0GAIgASgJEhcKD1ppTG9uZ1ZvdWNoZXJJZBgD\r\n            IAEoCRIYChBaaWxvbmdWb3VjaGVyTnVtGAQgASgFYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(RechargeStoreDeliverItemNtf), RechargeStoreDeliverItemNtf.Parser, new string[4] { "ItemId", "RechargeMoneyNum", "ChangedItems", "OrderId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RechargeStoreResetFirstRechargeNtf), RechargeStoreResetFirstRechargeNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoucherRechargeReq), VoucherRechargeReq.Parser, new string[5] { "ZiLongVoucherId", "ZiLongItemId", "ZiLongItemRegisterId", "CustomParams", "ZiLongItemPrice" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoucherRechargeAck), VoucherRechargeAck.Parser, new string[5] { "Result", "ZiLongResult", "ZiLongVoucherId", "CustomParams", "ZilongVoucherNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoucherNumQueryReq), VoucherNumQueryReq.Parser, new string[1] { "ZiLongVoucherId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoucherNumQueryAck), VoucherNumQueryAck.Parser, new string[4] { "Result", "ZiLongResult", "ZiLongVoucherId", "ZilongVoucherNum" }, null, null, null)
		}));
	}
}
