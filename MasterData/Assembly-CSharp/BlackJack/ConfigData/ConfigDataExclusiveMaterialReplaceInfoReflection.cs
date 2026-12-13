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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhRXhjbHVzaXZlTWF0ZXJpYWxSZXBsYWNlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8igAQKJkNvbmZpZ0RhdGFFeGNsdXNp\r\n            dmVNYXRlcmlhbFJlcGxhY2VJbmZvEgoKAklEGAIgASgFEhwKFElubmVyUG93\r\n            ZXJNYXRlcmlhbElkGAMgASgFEh4KFkRpdmluZVdlYXBvbk1hdGVyaWFsSWQY\r\n            BCABKAUSHAoUSW5uZXJGb3JjZU1hdGVyaWFsSWQYBSABKAUSHQoVQXJjYW5l\r\n            U2tpbGxNYXRlcmlhbElkGAYgASgFEh8KF0lubmVyUG93ZXJSZWN5Y2xlTWFp\r\n            bElkGAcgASgFEiEKGURpdmluZVdlYXBvblJlY3ljbGVNYWlsSWQYCCABKAUS\r\n            HwoXSW5uZXJGb3JjZVJlY3ljbGVNYWlsSWQYCSABKAUSIAoYQXJjYW5lU2tp\r\n            bGxSZWN5Y2xlTWFpbElkGAogASgFEhwKFFN0YXJDcnlzdGFsQXR0YWNrU1NS\r\n            GAsgASgFEhwKFFN0YXJDcnlzdGFsRGVmZW5kU1NSGAwgASgFEhgKEFN0YXJD\r\n            cnlzdGFsSHBTU1IYDSABKAUSJgoeU3RhckNyeXN0YWxBdHRhY2tSZWN5Y2xl\r\n            TWFpbElkGA4gASgFEiYKHlN0YXJDcnlzdGFsRGVmZW5kUmVjeWNsZU1haWxJ\r\n            ZBgPIAEoBRIiChpTdGFyQ3J5c3RhbEhwUmVjeWNsZU1haWxJZBgQIAEoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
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
