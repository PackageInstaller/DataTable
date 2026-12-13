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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1cnVDb21wYW5pb25BZmZpeEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIrkCCiFDb25maWdEYXRhSml1cnVDb21wYW5p\r\n            b25BZmZpeEluZm8SCgoCSUQYAiABKAUSLQoEVHlwZRgDIAEoDjIfLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkFmZml4VHlwZRI9CgxFZmZlY3RUYXJnZXQYBCAB\r\n            KA4yJy5CbGFja0phY2suQ29uZmlnRGF0YS5BZmZpeEVmZmVjdFRhcmdldBIR\r\n            CglQYXJhbUxpc3QYBSADKAUSDAoESWNvbhgGIAEoCRIPCgdWaXNpYmxlGAcg\r\n            ASgIEkAKCUVudGVyVHlwZRgIIAEoDjItLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkppdXJ1Q29tcGFuaW9uRW50ZXJUeXBlEhIKCk5hbWVTdHJLZXkYCSABKAkS\r\n            EgoKRGVzY1N0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionAffixInfo), ConfigDataJiuruCompanionAffixInfo.Parser, new string[9] { "ID", "Type", "EffectTarget", "ParamList", "Icon", "Visible", "EnterType", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
