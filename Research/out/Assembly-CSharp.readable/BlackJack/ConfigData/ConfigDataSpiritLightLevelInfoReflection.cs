using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpiritLightLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpiritLightLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU3Bpcml0TGlnaHRMZXZlbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIuUDCh5Db25maWdEYXRhU3Bpcml0TGlnaHRMZXZl\r\n            bEluZm8SCgoCSUQYAiABKAUSEAoIUHJlTGV2ZWwYAyABKAUSFwoPT3BlblBs\r\n            YXllckxldmVsGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5l\r\n            cmd5RmFpbBgGIAEoBRIZChFUZWFtUmV0cmVhdEVuZXJneRgHIAEoBRIUCgxN\r\n            b25zdGVyTGV2ZWwYCCABKAUSFQoNQmF0dGxlU2NlbmVJZBgJIAEoBRIZChFU\r\n            ZWFtQmF0dGxlU2NlbmVJZBgKIAEoBRIMCgRCdWZmGAsgAygFEhEKCVBsYXll\r\n            ckV4cBgMIAEoBRIPCgdDaGFyRXhwGA0gASgFEgwKBEdvbGQYDiABKAUSDgoG\r\n            RHJvcElkGA8gASgFEhMKC0RhaWx5RHJvcElkGBAgASgFEhkKEUZpcnN0UmV3\r\n            YXJkRHJvcElkGBEgASgFEhYKDlRlYW1QbHVzRHJvcElkGBIgASgFEhcKD1N3\r\n            ZWVwUGx1c0Ryb3BJZBgTIAEoBRIZChFOb3ZpY2VTcGVlZFJld2FyZBgUIAEo\r\n            BRIMCgRJY29uGBUgASgJEhAKCFN0cmF0ZWd5GBYgASgJEhIKCk5hbWVTdHJL\r\n            ZXkYFyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpiritLightLevelInfo), ConfigDataSpiritLightLevelInfo.Parser, new string[22]
			{
				"ID", "PreLevel", "OpenPlayerLevel", "EnergySuccess", "EnergyFail", "TeamRetreatEnergy", "MonsterLevel", "BattleSceneId", "TeamBattleSceneId", "Buff",
				"PlayerExp", "CharExp", "Gold", "DropId", "DailyDropId", "FirstRewardDropId", "TeamPlusDropId", "SweepPlusDropId", "NoviceSpeedReward", "Icon",
				"Strategy", "NameStrKey"
			}, null, null, null)
		}));
	}
}
