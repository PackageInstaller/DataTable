using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRelicBattleLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRelicBattleLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUmVsaWNCYXR0bGVMZXZlbEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIqsCCh5Db25maWdEYXRhUmVsaWNCYXR0bGVMZXZl\n            bEluZm8SCgoCSUQYAiABKAUSPQoJTGV2ZWxUeXBlGAMgASgOMiouQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuUmVsaWNCYXR0bGVMZXZlbFR5cGUSEgoKUHJlTGV2\n            ZWxJZBgEIAEoBRISCgpEaWZmaWN1bHR5GAUgASgFEhcKD0ZpcnN0UGFzc0Vu\n            ZXJneRgGIAEoBRIRCglQbGF5ZXJFeHAYByABKAUSFAoMQ2hhcmFjdGVyRXhw\n            GAggASgFEhUKDUJhdHRsZVNjZW5lSWQYCSABKAUSEAoIUmVsaWNQb3MYCiAB\n            KAUSFwoPRmlyc3RQYXNzRHJvcElkGAsgASgFEhIKClNob3dDaGFySWQYDCAB\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleLevelInfo), ConfigDataRelicBattleLevelInfo.Parser, new string[11]
			{
				"ID", "LevelType", "PreLevelId", "Difficulty", "FirstPassEnergy", "PlayerExp", "CharacterExp", "BattleSceneId", "RelicPos", "FirstPassDropId",
				"ShowCharId"
			}, null, null, null)
		}));
	}
}
