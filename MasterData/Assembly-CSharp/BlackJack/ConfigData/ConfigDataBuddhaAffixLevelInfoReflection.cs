using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaAffixLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaAffixLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQnVkZGhhQWZmaXhMZXZlbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIs8DCh5Db25maWdEYXRhQnVkZGhhQWZmaXhMZXZl\r\n            bEluZm8SCgoCSUQYAiABKAUSDQoFR3JvdXAYAyABKAUSRQoOQ29weUJhdHRs\r\n            ZVR5cGUYBCABKA4yLS5CbGFja0phY2suQ29uZmlnRGF0YS5PbGRSZWdpb25D\r\n            b3B5QmF0dGxlVHlwZRINCgVMZXZlbBgFIAEoBRIQCghNaW5MZXZlbBgGIAEo\r\n            BRIQCghNYXhMZXZlbBgHIAEoBRIWCg5VbmxvY2tNYXhTY29yZRgIIAEoBRIT\r\n            CgtPdXJBZmZpeElkcxgJIAMoBRIiChpTZWxlY3RTdXBwb3J0QWZmaXhNYXhD\r\n            b3VudBgKIAEoBRIVCg1FbmVteUFmZml4SWRzGAsgAygFEhAKCFNjb3JlTWF4\r\n            GAwgASgFEhUKDUJhdHRsZVNjZW5lSWQYDSABKAUSFgoOU2NvcmVSZXdhcmRJ\r\n            ZHMYDiADKAUSDgoGRW5lcmd5GA8gASgFEhEKCVBsYXllckV4cBgQIAEoBRIU\r\n            CgxDaGFyYWN0ZXJFeHAYESABKAUSDgoGRHJvcElkGBIgASgFEiYKHkRpZmZp\r\n            Y3VsdHlTY29yZUJhdHRsZUFzc2lzdElkcxgTIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaAffixLevelInfo), ConfigDataBuddhaAffixLevelInfo.Parser, new string[18]
			{
				"ID", "Group", "CopyBattleType", "Level", "MinLevel", "MaxLevel", "UnlockMaxScore", "OurAffixIds", "SelectSupportAffixMaxCount", "EnemyAffixIds",
				"ScoreMax", "BattleSceneId", "ScoreRewardIds", "Energy", "PlayerExp", "CharacterExp", "DropId", "DifficultyScoreBattleAssistIds"
			}, null, null, null)
		}));
	}
}
