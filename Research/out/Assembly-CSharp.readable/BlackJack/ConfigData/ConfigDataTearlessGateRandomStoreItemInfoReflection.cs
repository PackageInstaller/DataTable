using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateRandomStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateRandomStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVGVhcmxlc3NHYXRlUmFuZG9tU3RvcmVJdGVtSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i+QEKKUNvbmZpZ0RhdGFUZWFy\r\n            bGVzc0dhdGVSYW5kb21TdG9yZUl0ZW1JbmZvEgoKAklEGAIgASgFEjAKCEl0\r\n            ZW1UeXBlGAMgASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbVR5cGUS\r\n            DgoGSXRlbUlkGAQgASgFEg0KBUNvdW50GAUgASgFEjEKCU5lZWRJdGVtcxgG\r\n            IAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhIKClNlbGxO\r\n            dW1NYXgYByABKAUSFAoMRGlzcGxheU9yZGVyGAggASgFEhIKCk5hbWVTdHJL\r\n            ZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateRandomStoreItemInfo), ConfigDataTearlessGateRandomStoreItemInfo.Parser, new string[8] { "ID", "ItemType", "ItemId", "Count", "NeedItems", "SellNumMax", "DisplayOrder", "NameStrKey" }, null, null, null)
		}));
	}
}
