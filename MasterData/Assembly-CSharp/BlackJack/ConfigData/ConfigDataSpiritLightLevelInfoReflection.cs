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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhU3Bpcml0TGlnaHRMZXZlbEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIuUDCh5Db25maWdEYXRhU3Bpcml0TGlnaHRMZXZl\n            bEluZm8SCgoCSUQYAiABKAUSEAoIUHJlTGV2ZWwYAyABKAUSFwoPT3BlblBs\n            YXllckxldmVsGAQgASgFEhUKDUVuZXJneVN1Y2Nlc3MYBSABKAUSEgoKRW5l\n            cmd5RmFpbBgGIAEoBRIZChFUZWFtUmV0cmVhdEVuZXJneRgHIAEoBRIUCgxN\n            b25zdGVyTGV2ZWwYCCABKAUSFQoNQmF0dGxlU2NlbmVJZBgJIAEoBRIZChFU\n            ZWFtQmF0dGxlU2NlbmVJZBgKIAEoBRIMCgRCdWZmGAsgAygFEhEKCVBsYXll\n            ckV4cBgMIAEoBRIPCgdDaGFyRXhwGA0gASgFEgwKBEdvbGQYDiABKAUSDgoG\n            RHJvcElkGA8gASgFEhMKC0RhaWx5RHJvcElkGBAgASgFEhkKEUZpcnN0UmV3\n            YXJkRHJvcElkGBEgASgFEhYKDlRlYW1QbHVzRHJvcElkGBIgASgFEhcKD1N3\n            ZWVwUGx1c0Ryb3BJZBgTIAEoBRIZChFOb3ZpY2VTcGVlZFJld2FyZBgUIAEo\n            BRIMCgRJY29uGBUgASgJEhAKCFN0cmF0ZWd5GBYgASgJEhIKCk5hbWVTdHJL\n            ZXkYFyABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
