using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeCliqueInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeCliqueInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i7AUKI0NvbmZpZ0RhdGFDbGlxdWVDaGFs\n            bGVuZ2VDbGlxdWVJbmZvEgoKAklEGAIgASgFEhkKEUNhblBhc3NGaXJzdExl\n            dmVsGAMgASgIEhkKEUlzQWNjdW11bGF0ZVRpbWVzGAQgASgIEiIKGk5lZWRT\n            ZW5kTm9ybWFsRmlyc3RSZXdhcmRzGAUgASgIEh0KFVNlbmRGaXJzdFJld2Fy\n            ZHNMZXZlbBgGIAEoBRIOCgZNYWlsSWQYByABKAUSDwoHTWFwUGF0aBgIIAEo\n            CRIRCglCZ1Jlc1BhdGgYCSABKAkSGgoSQ2hhbGxlbmdlQmdSZXNQYXRoGAog\n            ASgJEhQKDFVJUHJlZmFiUGF0aBgLIAEoCRIPCgdVSUluZGV4GAwgASgFEhQK\n            DERlZmF1bHRFbnRlchgNIAEoBRISCgpTb3J0V2VpZ2h0GA4gASgFEiIKGkNo\n            YWxsZW5nZU1vZGVVbmxvY2tMZXZlbElkGA8gASgFEhcKD0pvdXJuZXlJY29u\n            UGF0aBgQIAEoCRIRCglTd2VlcFR5cGUYESABKAUSMQoJU2hvd0l0ZW1zGBIg\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SNwoIUmFua1R5\n            cGUYEyABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5raW5nTGlzdFR5\n            cGUSPgoOVW5sb2NrRnVuY1R5cGUYFCABKA4yJi5CbGFja0phY2suQ29uZmln\n            RGF0YS5HYW1lRnVuY3Rpb25UeXBlEjUKCEhpZGVDb25kGBUgAygLMiMuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJEChJFcXVpcFNlcGFy\n            YXRvclR5cGUYFiABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5FcXVpcFNl\n            cGFyYXRvclR5cGUSEgoKTmFtZVN0cktleRgXIAEoCRISCgpEZXNjU3RyS2V5\n            GBggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeCliqueInfo), ConfigDataCliqueChallengeCliqueInfo.Parser, new string[23]
			{
				"ID", "CanPassFirstLevel", "IsAccumulateTimes", "NeedSendNormalFirstRewards", "SendFirstRewardsLevel", "MailId", "MapPath", "BgResPath", "ChallengeBgResPath", "UIPrefabPath",
				"UIIndex", "DefaultEnter", "SortWeight", "ChallengeModeUnlockLevelId", "JourneyIconPath", "SweepType", "ShowItems", "RankType", "UnlockFuncType", "HideCond",
				"EquipSeparatorType", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
