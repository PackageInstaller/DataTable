using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterFastUpgradeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterFastUpgradeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhcmFjdGVyRmFzdFVwZ3JhZGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLpAgoiQ29uZmlnRGF0YUNoYXJhY3RlckZh\r\n            c3RVcGdyYWRlSW5mbxIKCgJJRBgCIAEoBRISCgpMZXZlbEdyb3VwGAMgASgF\r\n            EhYKDk1haW5Jbm5lckxldmVsGAQgASgFEhkKEUlubmVyRm9yY2VSZWZpbmVk\r\n            GAUgASgFEhMKC1dlYXBvbkxldmVsGAYgASgFEhgKEFdlYXBvbkdyYWRlTGV2\r\n            ZWwYByABKAUSGQoRRXF1aXBTZWN0aW9uTGV2ZWwYCCABKAUSGAoQU1N0YXJn\r\n            YXppbmdMZXZlbBgJIAMoBRIYChBCU3RhcmdhemluZ0xldmVsGAogAygFEhIK\r\n            CkN1ckJpZ1N0YXIYCyABKAUSGQoRRGl2aW5lV2VhcG9uTGV2ZWwYDCABKAUS\r\n            QwoMRGl2aW5lV2VhcG9uGA0gAygLMi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            RGl2aW5lV2VhcG9uUHJvY2Vzc0luZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterFastUpgradeInfo), ConfigDataCharacterFastUpgradeInfo.Parser, new string[12]
			{
				"ID", "LevelGroup", "MainInnerLevel", "InnerForceRefined", "WeaponLevel", "WeaponGradeLevel", "EquipSectionLevel", "SStargazingLevel", "BStargazingLevel", "CurBigStar",
				"DivineWeaponLevel", "DivineWeapon"
			}, null, null, null)
		}));
	}
}
