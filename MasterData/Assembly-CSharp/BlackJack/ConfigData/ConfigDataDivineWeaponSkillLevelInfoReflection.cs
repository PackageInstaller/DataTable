using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponSkillLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponSkillLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhRGl2aW5lV2VhcG9uU2tpbGxMZXZlbEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIlMKJENvbmZpZ0RhdGFEaXZpbmVXZWFw\n            b25Ta2lsbExldmVsSW5mbxIKCgJJRBgCIAEoBRIfChdOZWVkU3RhckNyeXN0\n            YWxMZXZlbFN1bRgDIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponSkillLevelInfo), ConfigDataDivineWeaponSkillLevelInfo.Parser, new string[2] { "ID", "NeedStarCrystalLevelSum" }, null, null, null)
		}));
	}
}
