using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArrestWarrantLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArrestWarrantLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQXJyZXN0V2FycmFudExldmVsSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8imwMKIENvbmZpZ0RhdGFBcnJlc3RXYXJyYW50\r\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEgwKBE5hbWUYAyABKAkSFwoPT3BlblBs\r\n            YXllckxldmVsGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5l\r\n            cmd5RmFpbBgGIAEoBRISCgpUaWNrZXRDb3N0GAcgASgFEhUKDUJhdHRsZVNj\r\n            ZW5lSWQYCCABKAUSFAoMTW9uc3RlckxldmVsGAkgASgFEhEKCVBsYXllckV4\r\n            cBgKIAEoBRIPCgdDaGFyRXhwGAsgASgFEhIKCkJhbmRpdHNfSUQYDCADKAUS\r\n            EQoJRnVsbE1vbmV5GA0gASgFEgwKBEljb24YDiABKAkSGQoRTm92aWNlU3Bl\r\n            ZWRSZXdhcmQYDyABKAUSFgoOU3RyYXRlZ3lTdHJLZXkYECABKAkSGQoRT2Zm\r\n            aWNlck5hbWVTdHJLZXkYESABKAkSGAoQVGFyZ2V0TmFtZVN0cktleRgSIAEo\r\n            CRIXCg9UaXRsZU5hbWVTdHJLZXkYEyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArrestWarrantLevelInfo), ConfigDataArrestWarrantLevelInfo.Parser, new string[18]
			{
				"ID", "Name", "OpenPlayerLevel", "EnergySuccess", "EnergyFail", "TicketCost", "BattleSceneId", "MonsterLevel", "PlayerExp", "CharExp",
				"Bandits_ID", "FullMoney", "Icon", "NoviceSpeedReward", "StrategyStrKey", "OfficerNameStrKey", "TargetNameStrKey", "TitleNameStrKey"
			}, null, null, null)
		}));
	}
}
