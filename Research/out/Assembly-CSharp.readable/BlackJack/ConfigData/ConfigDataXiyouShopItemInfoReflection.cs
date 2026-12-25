using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouShopItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouShopItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhWGl5b3VTaG9wSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIqcBChtDb25maWdEYXRhWGl5b3VTaG9wSXRlbUluZm8S\r\n            CgoCSUQYAiABKAUSNQoEVHlwZRgDIAEoDjInLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLlhpeW91U2hvcEl0ZW1UeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgF\r\n            EgoKAlAzGAYgAygFEg0KBVByaWNlGAcgASgFEhIKCkRlc2NTdHJLZXkYCCAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouShopItemInfo), ConfigDataXiyouShopItemInfo.Parser, new string[7] { "ID", "Type", "P1", "P2", "P3", "Price", "DescStrKey" }, null, null, null)
		}));
	}
}
