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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhRXF1aXBTZXBhcmF0b3JLb25nRnVTZXR1cEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItMDCidDb25maWdEYXRhRXF1aXBT\r\n            ZXBhcmF0b3JLb25nRnVTZXR1cEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\r\n            ZBgDIAEoBRINCgVMZXZlbBgEIAEoBRISCgpJbm5lckxldmVsGAUgAygFEhcK\r\n            D0lubmVyRm9yY2VQb2ludBgGIAEoBRITCgtXZWFwb25MZXZlbBgHIAEoBRIY\r\n            ChBXZWFwb25HcmFkZUxldmVsGAggASgFEhkKEUVxdWlwU2VjdGlvbkxldmVs\r\n            GAkgASgFEhgKEFNTdGFyZ2F6aW5nTGV2ZWwYCiADKAUSGAoQQlN0YXJnYXpp\r\n            bmdMZXZlbBgLIAMoBRISCgpDdXJCaWdTdGFyGAwgASgFEhkKEURpdmluZVdl\r\n            YXBvbkxldmVsGA0gASgFEkMKDERpdmluZVdlYXBvbhgOIAMoCzItLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkRpdmluZVdlYXBvblByb2Nlc3NJbmZvEhMKC1N0\r\n            YXJDcnlzdGFsGA8gAygFEhkKEUlubmVyRm9yY2VSZWZpbmVkGBAgASgFEhkK\r\n            EUlubmVyQXJjYW5lU2tpbGxzGBEgASgFEhIKCk5hbWVTdHJLZXkYEiABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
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
