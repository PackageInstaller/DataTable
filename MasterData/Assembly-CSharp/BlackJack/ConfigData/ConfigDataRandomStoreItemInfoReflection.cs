using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhUmFuZG9tU3RvcmVJdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i+QEKHUNvbmZpZ0RhdGFSYW5kb21TdG9yZUl0ZW1J\r\n            bmZvEgoKAklEGAIgASgFEg8KB1N0b3JlSUQYAyABKAUSEwoLTGV2ZWxab25l\r\n            SWQYBCABKAUSDAoETmFtZRgFIAEoCRIwCghJdGVtVHlwZRgGIAEoDjIeLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1UeXBlEg4KBkl0ZW1JZBgHIAEoBRIN\r\n            CgVDb3VudBgIIAEoBRI4CgxDdXJyZW5jeVR5cGUYCSABKA4yIi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5DdXJyZW5jeVR5cGUSDQoFUHJpY2UYCiABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomStoreItemInfo), ConfigDataRandomStoreItemInfo.Parser, new string[9] { "ID", "StoreID", "LevelZoneId", "Name", "ItemType", "ItemId", "Count", "CurrencyType", "Price" }, null, null, null)
		}));
	}
}
