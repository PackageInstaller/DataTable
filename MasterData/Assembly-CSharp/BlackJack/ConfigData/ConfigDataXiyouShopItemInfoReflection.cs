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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhWGl5b3VTaG9wSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIqcBChtDb25maWdEYXRhWGl5b3VTaG9wSXRlbUluZm8S\n            CgoCSUQYAiABKAUSNQoEVHlwZRgDIAEoDjInLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlhpeW91U2hvcEl0ZW1UeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgF\n            EgoKAlAzGAYgAygFEg0KBVByaWNlGAcgASgFEhIKCkRlc2NTdHJLZXkYCCAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouShopItemInfo), ConfigDataXiyouShopItemInfo.Parser, new string[7] { "ID", "Type", "P1", "P2", "P3", "Price", "DescStrKey" }, null, null, null)
		}));
	}
}
