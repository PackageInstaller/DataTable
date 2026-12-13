using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoChallengeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoChallengeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhRmFCYW9DaGFsbGVuZ2VMZXZlbEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIoQDCiFDb25maWdEYXRhRmFCYW9DaGFsbGVu\n            Z2VMZXZlbEluZm8SCgoCSUQYAiABKAUSFwoPTGV2ZWxEaWZmaWN1bHR5GAMg\n            ASgFEhMKC0xldmVsTnVtYmVyGAQgASgFEhEKCVVubG9ja0RheRgFIAEoBRIP\n            CgdGYUJhb0lkGAYgASgFEhIKCkZhQmFvTGV2ZWwYByABKAUSFQoNQmF0dGxl\n            U2NlbmVJZBgIIAEoBRIaChJGaXJzdEVuZXJneVN1Y2Nlc3MYCSABKAUSFQoN\n            RW5lcmd5U3VjY2VzcxgKIAEoBRIfChdGaXJzdENoYXJhY3RlckV4cFJld2Fy\n            ZBgLIAEoBRIaChJDaGFyYWN0ZXJFeHBSZXdhcmQYDCABKAUSFgoORmlyc3RQ\n            bGF5ZXJFeHAYDSABKAUSEQoJUGxheWVyRXhwGA4gASgFEhAKCE1vbnN0ZXJz\n            GA8gAygFEhUKDU1vbnN0ZXJTa2lsbHMYECADKAUSEgoKRGVzY1N0cktleRgR\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoChallengeLevelInfo), ConfigDataFaBaoChallengeLevelInfo.Parser, new string[16]
			{
				"ID", "LevelDifficulty", "LevelNumber", "UnlockDay", "FaBaoId", "FaBaoLevel", "BattleSceneId", "FirstEnergySuccess", "EnergySuccess", "FirstCharacterExpReward",
				"CharacterExpReward", "FirstPlayerExp", "PlayerExp", "Monsters", "MonsterSkills", "DescStrKey"
			}, null, null, null)
		}));
	}
}
