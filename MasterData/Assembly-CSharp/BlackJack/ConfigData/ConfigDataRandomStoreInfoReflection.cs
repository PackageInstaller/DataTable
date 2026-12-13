using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomStoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomStoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhUmFuZG9tU3RvcmVJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLVAQoZQ29uZmlnRGF0YVJhbmRvbVN0b3JlSW5mbxIKCgJJ\n            RBgCIAEoBRIRCglJdGVtQ291bnQYAyABKAUSQQoLUmVmcmVzaFR5cGUYBCAB\n            KA4yLC5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5kb21TdG9yZVJlZnJlc2hU\n            eXBlEg0KBVBhcmFtGAUgASgFEjgKDEN1cnJlbmN5VHlwZRgGIAEoDjIiLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkN1cnJlbmN5VHlwZRINCgVQcmljZRgHIAEo\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomStoreInfo), ConfigDataRandomStoreInfo.Parser, new string[6] { "ID", "ItemCount", "RefreshType", "Param", "CurrencyType", "Price" }, null, null, null)
		}));
	}
}
