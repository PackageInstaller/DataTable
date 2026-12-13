using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEquipSeparatorKongFuSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEquipSeparatorKongFuSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhRXF1aXBTZXBhcmF0b3JLb25nRnVTZXR1cEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItMDCidDb25maWdEYXRhRXF1aXBT\n            ZXBhcmF0b3JLb25nRnVTZXR1cEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\n            ZBgDIAEoBRINCgVMZXZlbBgEIAEoBRISCgpJbm5lckxldmVsGAUgAygFEhcK\n            D0lubmVyRm9yY2VQb2ludBgGIAEoBRITCgtXZWFwb25MZXZlbBgHIAEoBRIY\n            ChBXZWFwb25HcmFkZUxldmVsGAggASgFEhkKEUVxdWlwU2VjdGlvbkxldmVs\n            GAkgASgFEhgKEFNTdGFyZ2F6aW5nTGV2ZWwYCiADKAUSGAoQQlN0YXJnYXpp\n            bmdMZXZlbBgLIAMoBRISCgpDdXJCaWdTdGFyGAwgASgFEhkKEURpdmluZVdl\n            YXBvbkxldmVsGA0gASgFEkMKDERpdmluZVdlYXBvbhgOIAMoCzItLkJsYWNr\n            SmFjay5Db25maWdEYXRhLkRpdmluZVdlYXBvblByb2Nlc3NJbmZvEhMKC1N0\n            YXJDcnlzdGFsGA8gAygFEhkKEUlubmVyRm9yY2VSZWZpbmVkGBAgASgFEhkK\n            EUlubmVyQXJjYW5lU2tpbGxzGBEgASgFEhIKCk5hbWVTdHJLZXkYEiABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEquipSeparatorKongFuSetupInfo), ConfigDataEquipSeparatorKongFuSetupInfo.Parser, new string[17]
			{
				"ID", "GroupId", "Level", "InnerLevel", "InnerForcePoint", "WeaponLevel", "WeaponGradeLevel", "EquipSectionLevel", "SStargazingLevel", "BStargazingLevel",
				"CurBigStar", "DivineWeaponLevel", "DivineWeapon", "StarCrystal", "InnerForceRefined", "InnerArcaneSkills", "NameStrKey"
			}, null, null, null)
		}));
	}
}
