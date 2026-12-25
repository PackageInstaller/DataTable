using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhSml1UnVQcm9BZmZpeEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvItgBChtDb25maWdEYXRhSml1UnVQcm9BZmZpeEluZm8S\r\n            CgoCSUQYAiABKAUSPgoLQWZmaXhUYXJnZXQYAyABKA4yKS5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5KaXVSdVByb0FmZml4VGFyZ2V0EjoKCUFmZml4VHlwZRgE\r\n            IAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRhLkppdVJ1UHJvQWZmaXhUeXBl\r\n            EhAKCEFmZml4SWRzGAUgAygFEgwKBEljb24YBiABKAkSEQoJU3RhdGVOYW1l\r\n            GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProAffixInfo), ConfigDataJiuRuProAffixInfo.Parser, new string[6] { "ID", "AffixTarget", "AffixType", "AffixIds", "Icon", "StateName" }, null, null, null)
		}));
	}
}
