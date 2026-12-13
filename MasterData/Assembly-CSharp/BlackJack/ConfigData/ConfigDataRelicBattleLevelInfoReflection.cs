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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUmVsaWNCYXR0bGVMZXZlbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqsCCh5Db25maWdEYXRhUmVsaWNCYXR0bGVMZXZl\r\n            bEluZm8SCgoCSUQYAiABKAUSPQoJTGV2ZWxUeXBlGAMgASgOMiouQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuUmVsaWNCYXR0bGVMZXZlbFR5cGUSEgoKUHJlTGV2\r\n            ZWxJZBgEIAEoBRISCgpEaWZmaWN1bHR5GAUgASgFEhcKD0ZpcnN0UGFzc0Vu\r\n            ZXJneRgGIAEoBRIRCglQbGF5ZXJFeHAYByABKAUSFAoMQ2hhcmFjdGVyRXhw\r\n            GAggASgFEhUKDUJhdHRsZVNjZW5lSWQYCSABKAUSEAoIUmVsaWNQb3MYCiAB\r\n            KAUSFwoPRmlyc3RQYXNzRHJvcElkGAsgASgFEhIKClNob3dDaGFySWQYDCAB\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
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
