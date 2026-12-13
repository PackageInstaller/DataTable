using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruCompanionAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruCompanionAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25BZmZpeEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIrkCCiFDb25maWdEYXRhSml1cnVDb21wYW5p\n            b25BZmZpeEluZm8SCgoCSUQYAiABKAUSLQoEVHlwZRgDIAEoDjIfLkJsYWNr\n            SmFjay5Db25maWdEYXRhLkFmZml4VHlwZRI9CgxFZmZlY3RUYXJnZXQYBCAB\n            KA4yJy5CbGFja0phY2suQ29uZmlnRGF0YS5BZmZpeEVmZmVjdFRhcmdldBIR\n            CglQYXJhbUxpc3QYBSADKAUSDAoESWNvbhgGIAEoCRIPCgdWaXNpYmxlGAcg\n            ASgIEkAKCUVudGVyVHlwZRgIIAEoDjItLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkppdXJ1Q29tcGFuaW9uRW50ZXJUeXBlEhIKCk5hbWVTdHJLZXkYCSABKAkS\n            EgoKRGVzY1N0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionAffixInfo), ConfigDataJiuruCompanionAffixInfo.Parser, new string[9] { "ID", "Type", "EffectTarget", "ParamList", "Icon", "Visible", "EnterType", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
