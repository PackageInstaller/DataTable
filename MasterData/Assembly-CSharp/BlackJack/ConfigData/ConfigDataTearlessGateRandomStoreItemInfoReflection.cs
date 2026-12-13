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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci9Db25maWdEYXRhVGVhcmxlc3NHYXRlUmFuZG9tU3RvcmVJdGVtSW5mby5w\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i+QEKKUNvbmZpZ0RhdGFUZWFy\n            bGVzc0dhdGVSYW5kb21TdG9yZUl0ZW1JbmZvEgoKAklEGAIgASgFEjAKCEl0\n            ZW1UeXBlGAMgASgOMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbVR5cGUS\n            DgoGSXRlbUlkGAQgASgFEg0KBUNvdW50GAUgASgFEjEKCU5lZWRJdGVtcxgG\n            IAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhIKClNlbGxO\n            dW1NYXgYByABKAUSFAoMRGlzcGxheU9yZGVyGAggASgFEhIKCk5hbWVTdHJL\n            ZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateRandomStoreItemInfo), ConfigDataTearlessGateRandomStoreItemInfo.Parser, new string[8] { "ID", "ItemType", "ItemId", "Count", "NeedItems", "SellNumMax", "DisplayOrder", "NameStrKey" }, null, null, null)
		}));
	}
}
