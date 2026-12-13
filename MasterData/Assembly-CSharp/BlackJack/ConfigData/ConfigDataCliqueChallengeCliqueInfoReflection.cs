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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i7AUKI0NvbmZpZ0RhdGFDbGlxdWVDaGFs\r\n            bGVuZ2VDbGlxdWVJbmZvEgoKAklEGAIgASgFEhkKEUNhblBhc3NGaXJzdExl\r\n            dmVsGAMgASgIEhkKEUlzQWNjdW11bGF0ZVRpbWVzGAQgASgIEiIKGk5lZWRT\r\n            ZW5kTm9ybWFsRmlyc3RSZXdhcmRzGAUgASgIEh0KFVNlbmRGaXJzdFJld2Fy\r\n            ZHNMZXZlbBgGIAEoBRIOCgZNYWlsSWQYByABKAUSDwoHTWFwUGF0aBgIIAEo\r\n            CRIRCglCZ1Jlc1BhdGgYCSABKAkSGgoSQ2hhbGxlbmdlQmdSZXNQYXRoGAog\r\n            ASgJEhQKDFVJUHJlZmFiUGF0aBgLIAEoCRIPCgdVSUluZGV4GAwgASgFEhQK\r\n            DERlZmF1bHRFbnRlchgNIAEoBRISCgpTb3J0V2VpZ2h0GA4gASgFEiIKGkNo\r\n            YWxsZW5nZU1vZGVVbmxvY2tMZXZlbElkGA8gASgFEhcKD0pvdXJuZXlJY29u\r\n            UGF0aBgQIAEoCRIRCglTd2VlcFR5cGUYESABKAUSMQoJU2hvd0l0ZW1zGBIg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SNwoIUmFua1R5\r\n            cGUYEyABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5raW5nTGlzdFR5\r\n            cGUSPgoOVW5sb2NrRnVuY1R5cGUYFCABKA4yJi5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5HYW1lRnVuY3Rpb25UeXBlEjUKCEhpZGVDb25kGBUgAygLMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJEChJFcXVpcFNlcGFy\r\n            YXRvclR5cGUYFiABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5FcXVpcFNl\r\n            cGFyYXRvclR5cGUSEgoKTmFtZVN0cktleRgXIAEoCRISCgpEZXNjU3RyS2V5\r\n            GBggASgJYgZwcm90bzM="), new FileDescriptor[2]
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
