using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class FixedStoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FixedStoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChBGaXhlZFN0b3JlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2waEkNvbW1vbkRlZmluZS5wcm90byJrChhCdXlJdGVtRnJvbUZpeGVkU3Rv\r\n            cmVSZXESDwoHU3RvcmVJZBgBIAEoBRIYChBGaXhlZFN0b3JlSXRlbUlkGAIg\r\n            ASgFEhUKDVNlbGVjdGVkSW5kZXgYAyABKAUSDQoFQ291bnQYBCABKAUi0wEK\r\n            GEJ1eUl0ZW1Gcm9tRml4ZWRTdG9yZUFjaxIOCgZSZXN1bHQYASABKAUSDwoH\r\n            U3RvcmVJZBgCIAEoBRIYChBGaXhlZFN0b3JlSXRlbUlkGAMgASgFEhUKDVNl\r\n            bGVjdGVkSW5kZXgYBCABKAUSEwoLQ29uZmlybVRpbWUYBSABKAMSQQoMQ2hh\r\n            bmdlZEl0ZW1zGAYgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0JhZ0l0ZW1JbmZvEg0KBUNvdW50GAcgASgFYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(BuyItemFromFixedStoreReq), BuyItemFromFixedStoreReq.Parser, new string[4] { "StoreId", "FixedStoreItemId", "SelectedIndex", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyItemFromFixedStoreAck), BuyItemFromFixedStoreAck.Parser, new string[7] { "Result", "StoreId", "FixedStoreItemId", "SelectedIndex", "ConfirmTime", "ChangedItems", "Count" }, null, null, null)
		}));
	}
}
