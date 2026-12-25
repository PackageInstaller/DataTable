using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ExchangeStoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ExchangeStoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChNFeGNoYW5nZVN0b3JlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2waEkNvbW1vbkRlZmluZS5wcm90byJSChtCdXlJdGVtRnJvbUV4Y2hh\r\n            bmdlU3RvcmVSZXESDwoHU3RvcmVJZBgBIAEoBRITCgtTdG9yZUl0ZW1JZBgC\r\n            IAEoBRINCgVDb3VudBgDIAEoBSKlAQobQnV5SXRlbUZyb21FeGNoYW5nZVN0\r\n            b3JlQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdTdG9yZUlkGAIgASgFEhMKC1N0\r\n            b3JlSXRlbUlkGAMgASgFEkEKDENoYW5nZWRJdGVtcxgEIAMoCzIrLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxINCgVDb3Vu\r\n            dBgFIAEoBSJ6CiBCdXlJdGVtRnJvbUV4Y2hhbmdlU3RvcmVCYXRjaFJlcRIP\r\n            CgdTdG9yZUlkGAEgASgFEkUKDlN0b3JlSXRlbUluZm9zGAIgAygLMi0uQmxh\r\n            Y2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1N0b3JlSXRlbUluZm8izQEK\r\n            IEJ1eUl0ZW1Gcm9tRXhjaGFuZ2VTdG9yZUJhdGNoQWNrEg4KBlJlc3VsdBgB\r\n            IAEoBRIPCgdTdG9yZUlkGAIgASgFEkUKDlN0b3JlSXRlbUluZm9zGAMgAygL\r\n            Mi0uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1N0b3JlSXRlbUlu\r\n            Zm8SQQoMQ2hhbmdlZEl0ZW1zGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvIiAKDVN0b3JlU3dlZXBSZXESDwoH\r\n            U3RvcmVJZBgBIAEoBSJuCg1TdG9yZVN3ZWVwQWNrEg4KBlJlc3VsdBgBIAEo\r\n            BRIPCgdTdG9yZUlkGAIgASgFEjwKB1Jld2FyZHMYAyADKAsyKy5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(BuyItemFromExchangeStoreReq), BuyItemFromExchangeStoreReq.Parser, new string[3] { "StoreId", "StoreItemId", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromExchangeStoreAck), BuyItemFromExchangeStoreAck.Parser, new string[5] { "Result", "StoreId", "StoreItemId", "ChangedItems", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromExchangeStoreBatchReq), BuyItemFromExchangeStoreBatchReq.Parser, new string[2] { "StoreId", "StoreItemInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromExchangeStoreBatchAck), BuyItemFromExchangeStoreBatchAck.Parser, new string[4] { "Result", "StoreId", "StoreItemInfos", "ChangedItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StoreSweepReq), StoreSweepReq.Parser, new string[1] { "StoreId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(StoreSweepAck), StoreSweepAck.Parser, new string[3] { "Result", "StoreId", "Rewards" }, null, null, null)
		}));
	}
}
