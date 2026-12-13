using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaNewPublicHeroPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaNewPublicHeroPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhUGVha0FyZW5hTmV3UHVibGljSGVyb1Bvb2xJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKJBwooQ29uZmlnRGF0YVBlYWtB\n            cmVuYU5ld1B1YmxpY0hlcm9Qb29sSW5mbxIKCgJJRBgCIAEoBRINCgVMZXZl\n            bBgDIAEoBRIMCgRTdGFyGAQgASgFEhMKC0N1cnJlbnRTa2luGAUgASgFEhQK\n            DEtpbGxFZmZlY3RJZBgGIAEoBRITCgtTa2lsbElkTGlzdBgHIAMoBRIaChJQ\n            YXNzaXZlU2tpbGxJZExpc3QYCCADKAUSOgoJRXF1aXBMaXN0GAkgAygLMicu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBJbnN0YW5jZUluZm8SEwoLV2Vh\n            cG9uTGV2ZWwYCiABKAUSEwoLV2VhcG9uR3JhZGUYCyABKAUSQgoSV2VhcG9u\n            U291bEl0ZW1MaXN0GAwgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU291\n            bEluc3RhbmNlSW5mbxJIChZTdGFyZ2F6aW5nU3RlcEluZm9MaXN0GA0gAygL\n            MiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU3RhcmdhemluZ1N0ZXBJbmZvEkUK\n            E0JpZ1N0YXJTdGVwSW5mb0xpc3QYDiADKAsyKC5CbGFja0phY2suQ29uZmln\n            RGF0YS5TdGFyZ2F6aW5nU3RlcEluZm8SGwoTU2VsZWN0QmlnU3RhclN0ZXBJ\n            ZBgPIAEoBRISCgpJbm5lclBvd2VyGBAgAygFEhcKD0lubmVyRm9yY2VQb2lu\n            dBgRIAEoBRIdChVJbm5lckZvcmNlU2tpbGxJZExpc3QYEiADKAUSJAocSW5u\n            ZXJGb3JjZVBhc3NpdmVTa2lsbElkTGlzdBgTIAMoBRJKChhJbm5lckZvcmNl\n            UHJvcGVydGllc0xpc3QYFCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5D\n            b21tb25Qcm9wZXJ0eUluZm8SOAoORmV0dGVySW5mb0xpc3QYFSADKAsyIC5C\n            bGFja0phY2suQ29uZmlnRGF0YS5GZXR0ZXJJbmZvEkIKE1N0YXJDcnlzdGFs\n            SW5mb0xpc3QYFiADKAsyJS5CbGFja0phY2suQ29uZmlnRGF0YS5TdGFyQ3J5\n            c3RhbEluZm8SRAoURGl2aW5lV2VhcG9uSW5mb0xpc3QYFyADKAsyJi5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5EaXZpbmVXZWFwb25JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaNewPublicHeroPoolInfo), ConfigDataPeakArenaNewPublicHeroPoolInfo.Parser, new string[22]
			{
				"ID", "Level", "Star", "CurrentSkin", "KillEffectId", "SkillIdList", "PassiveSkillIdList", "EquipList", "WeaponLevel", "WeaponGrade",
				"WeaponSoulItemList", "StargazingStepInfoList", "BigStarStepInfoList", "SelectBigStarStepId", "InnerPower", "InnerForcePoint", "InnerForceSkillIdList", "InnerForcePassiveSkillIdList", "InnerForcePropertiesList", "FetterInfoList",
				"StarCrystalInfoList", "DivineWeaponInfoList"
			}, null, null, null)
		}));
	}
}
