using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponEnhanceUnitLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponEnhanceUnitLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhRGl2aW5lV2VhcG9uRW5oYW5jZVVuaXRMZXZlbEluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIucCCipDb25maWdEYXRhRGl2\n            aW5lV2VhcG9uRW5oYW5jZVVuaXRMZXZlbEluZm8SCgoCSUQYAiABKAUSEgoK\n            VmVyc2lvblRhZxgDIAEoBRIOCgZVbml0SWQYBCABKAUSDQoFTGV2ZWwYBSAB\n            KAUSDAoESWNvbhgGIAEoCRIPCgdPdXRJY29uGAcgASgJEjwKClByb3BlcnRp\n            ZXMYCCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21tb25Qcm9wZXJ0\n            eUluZm8SEwoLU2tpbGxCdWZJZHMYCSADKAUSMQoJTmVlZEl0ZW1zGAogAygL\n            Mh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEwoLQmF0dGxlUG93\n            ZXIYCyABKAUSEgoKTmFtZVN0cktleRgMIAEoCRIYChBVbmxvY2tEZXNjU3Ry\n            S2V5GA0gASgJEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponEnhanceUnitLevelInfo), ConfigDataDivineWeaponEnhanceUnitLevelInfo.Parser, new string[13]
			{
				"ID", "VersionTag", "UnitId", "Level", "Icon", "OutIcon", "Properties", "SkillBufIds", "NeedItems", "BattlePower",
				"NameStrKey", "UnlockDescStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
