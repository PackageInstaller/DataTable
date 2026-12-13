using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RandomStoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RandomStoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFSYW5kb21TdG9yZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8iJAoRUmFuZG9tU3RvcmVHZXRSZXES\r\n            DwoHU3RvcmVJZBgBIAEoBSJfChFSYW5kb21TdG9yZUdldEFjaxIOCgZSZXN1\r\n            bHQYASABKAUSOgoFU3RvcmUYAiABKAsyKy5CbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2wuUHJvUmFuZG9tU3RvcmUiKAoVUmFuZG9tU3RvcmVSZWZyZXNo\r\n            UmVxEg8KB1N0b3JlSWQYASABKAUiYwoVUmFuZG9tU3RvcmVSZWZyZXNoQWNr\r\n            Eg4KBlJlc3VsdBgBIAEoBRI6CgVTdG9yZRgCIAEoCzIrLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9SYW5kb21TdG9yZSJhChlCdXlJdGVtRnJv\r\n            bVJhbmRvbVN0b3JlUmVxEg8KB1N0b3JlSWQYASABKAUSDQoFSW5kZXgYAiAB\r\n            KAUSFQoNU2VsZWN0ZWRJbmRleBgDIAEoBRINCgVDb3VudBgEIAEoBSLJAQoZ\r\n            QnV5SXRlbUZyb21SYW5kb21TdG9yZUFjaxIOCgZSZXN1bHQYASABKAUSDwoH\r\n            U3RvcmVJZBgCIAEoBRINCgVJbmRleBgDIAEoBRIVCg1TZWxlY3RlZEluZGV4\r\n            GAQgASgFEhMKC1N0b3JlSXRlbUlkGAUgASgFEkEKDENoYW5nZWRJdGVtcxgG\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbxINCgVDb3VudBgHIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(RandomStoreGetReq), RandomStoreGetReq.Parser, new string[1] { "StoreId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RandomStoreGetAck), RandomStoreGetAck.Parser, new string[2] { "Result", "Store" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RandomStoreRefreshReq), RandomStoreRefreshReq.Parser, new string[1] { "StoreId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RandomStoreRefreshAck), RandomStoreRefreshAck.Parser, new string[2] { "Result", "Store" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromRandomStoreReq), BuyItemFromRandomStoreReq.Parser, new string[4] { "StoreId", "Index", "SelectedIndex", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromRandomStoreAck), BuyItemFromRandomStoreAck.Parser, new string[7] { "Result", "StoreId", "Index", "SelectedIndex", "StoreItemId", "ChangedItems", "Count" }, null, null, null)
		}));
	}
}
