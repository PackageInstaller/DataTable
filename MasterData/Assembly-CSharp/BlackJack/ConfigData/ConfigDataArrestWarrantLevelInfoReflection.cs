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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQXJyZXN0V2FycmFudExldmVsSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8imwMKIENvbmZpZ0RhdGFBcnJlc3RXYXJyYW50\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEgwKBE5hbWUYAyABKAkSFwoPT3BlblBs\n            YXllckxldmVsGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5l\n            cmd5RmFpbBgGIAEoBRISCgpUaWNrZXRDb3N0GAcgASgFEhUKDUJhdHRsZVNj\n            ZW5lSWQYCCABKAUSFAoMTW9uc3RlckxldmVsGAkgASgFEhEKCVBsYXllckV4\n            cBgKIAEoBRIPCgdDaGFyRXhwGAsgASgFEhIKCkJhbmRpdHNfSUQYDCADKAUS\n            EQoJRnVsbE1vbmV5GA0gASgFEgwKBEljb24YDiABKAkSGQoRTm92aWNlU3Bl\n            ZWRSZXdhcmQYDyABKAUSFgoOU3RyYXRlZ3lTdHJLZXkYECABKAkSGQoRT2Zm\n            aWNlck5hbWVTdHJLZXkYESABKAkSGAoQVGFyZ2V0TmFtZVN0cktleRgSIAEo\n            CRIXCg9UaXRsZU5hbWVTdHJLZXkYEyABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
