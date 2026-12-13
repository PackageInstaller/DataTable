using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhV3VEYW9DdXBBZmZpeEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvItIBChtDb25maWdEYXRhV3VEYW9DdXBBZmZpeEluZm8S\n            CgoCSUQYAiABKAUSLQoEVHlwZRgDIAEoDjIfLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkFmZml4VHlwZRI9CgxFZmZlY3RUYXJnZXQYBCABKA4yJy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5BZmZpeEVmZmVjdFRhcmdldBIRCglQYXJhbUxpc3QY\n            BSADKAUSEgoKTmFtZVN0cktleRgGIAEoCRISCgpEZXNjU3RyS2V5GAcgASgJ\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupAffixInfo), ConfigDataWuDaoCupAffixInfo.Parser, new string[6] { "ID", "Type", "EffectTarget", "ParamList", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
