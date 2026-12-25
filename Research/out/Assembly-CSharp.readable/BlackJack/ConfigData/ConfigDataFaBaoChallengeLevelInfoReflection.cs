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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRmFCYW9DaGFsbGVuZ2VMZXZlbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIoQDCiFDb25maWdEYXRhRmFCYW9DaGFsbGVu\r\n            Z2VMZXZlbEluZm8SCgoCSUQYAiABKAUSFwoPTGV2ZWxEaWZmaWN1bHR5GAMg\r\n            ASgFEhMKC0xldmVsTnVtYmVyGAQgASgFEhEKCVVubG9ja0RheRgFIAEoBRIP\r\n            CgdGYUJhb0lkGAYgASgFEhIKCkZhQmFvTGV2ZWwYByABKAUSFQoNQmF0dGxl\r\n            U2NlbmVJZBgIIAEoBRIaChJGaXJzdEVuZXJneVN1Y2Nlc3MYCSABKAUSFQoN\r\n            RW5lcmd5U3VjY2VzcxgKIAEoBRIfChdGaXJzdENoYXJhY3RlckV4cFJld2Fy\r\n            ZBgLIAEoBRIaChJDaGFyYWN0ZXJFeHBSZXdhcmQYDCABKAUSFgoORmlyc3RQ\r\n            bGF5ZXJFeHAYDSABKAUSEQoJUGxheWVyRXhwGA4gASgFEhAKCE1vbnN0ZXJz\r\n            GA8gAygFEhUKDU1vbnN0ZXJTa2lsbHMYECADKAUSEgoKRGVzY1N0cktleRgR\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
