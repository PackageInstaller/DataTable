using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhV3VEYW9DdXBMZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIp8BChtDb25maWdEYXRhV3VEYW9DdXBMZXZlbEluZm8S\n            CgoCSUQYAiABKAUSDgoGU2VjdElkGAMgASgFEhIKCkRpZmZpY3VsdHkYBCAB\n            KAUSEgoKUHJvc3Blcml0eRgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgF\n            EhEKCUFmZml4TGlzdBgHIAMoBRISCgpOYW1lU3RyS2V5GAggASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupLevelInfo), ConfigDataWuDaoCupLevelInfo.Parser, new string[7] { "ID", "SectId", "Difficulty", "Prosperity", "BattleSceneId", "AffixList", "NameStrKey" }, null, null, null)
		}));
	}
}
