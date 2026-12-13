using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExclusiveMaterialReplaceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExclusiveMaterialReplaceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhRXhjbHVzaXZlTWF0ZXJpYWxSZXBsYWNlSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8igAQKJkNvbmZpZ0RhdGFFeGNsdXNp\n            dmVNYXRlcmlhbFJlcGxhY2VJbmZvEgoKAklEGAIgASgFEhwKFElubmVyUG93\n            ZXJNYXRlcmlhbElkGAMgASgFEh4KFkRpdmluZVdlYXBvbk1hdGVyaWFsSWQY\n            BCABKAUSHAoUSW5uZXJGb3JjZU1hdGVyaWFsSWQYBSABKAUSHQoVQXJjYW5l\n            U2tpbGxNYXRlcmlhbElkGAYgASgFEh8KF0lubmVyUG93ZXJSZWN5Y2xlTWFp\n            bElkGAcgASgFEiEKGURpdmluZVdlYXBvblJlY3ljbGVNYWlsSWQYCCABKAUS\n            HwoXSW5uZXJGb3JjZVJlY3ljbGVNYWlsSWQYCSABKAUSIAoYQXJjYW5lU2tp\n            bGxSZWN5Y2xlTWFpbElkGAogASgFEhwKFFN0YXJDcnlzdGFsQXR0YWNrU1NS\n            GAsgASgFEhwKFFN0YXJDcnlzdGFsRGVmZW5kU1NSGAwgASgFEhgKEFN0YXJD\n            cnlzdGFsSHBTU1IYDSABKAUSJgoeU3RhckNyeXN0YWxBdHRhY2tSZWN5Y2xl\n            TWFpbElkGA4gASgFEiYKHlN0YXJDcnlzdGFsRGVmZW5kUmVjeWNsZU1haWxJ\n            ZBgPIAEoBRIiChpTdGFyQ3J5c3RhbEhwUmVjeWNsZU1haWxJZBgQIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExclusiveMaterialReplaceInfo), ConfigDataExclusiveMaterialReplaceInfo.Parser, new string[15]
			{
				"ID", "InnerPowerMaterialId", "DivineWeaponMaterialId", "InnerForceMaterialId", "ArcaneSkillMaterialId", "InnerPowerRecycleMailId", "DivineWeaponRecycleMailId", "InnerForceRecycleMailId", "ArcaneSkillRecycleMailId", "StarCrystalAttackSSR",
				"StarCrystalDefendSSR", "StarCrystalHpSSR", "StarCrystalAttackRecycleMailId", "StarCrystalDefendRecycleMailId", "StarCrystalHpRecycleMailId"
			}, null, null, null)
		}));
	}
}
