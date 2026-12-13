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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhQnVkZGhhQWZmaXhMZXZlbEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIs8DCh5Db25maWdEYXRhQnVkZGhhQWZmaXhMZXZl\n            bEluZm8SCgoCSUQYAiABKAUSDQoFR3JvdXAYAyABKAUSRQoOQ29weUJhdHRs\n            ZVR5cGUYBCABKA4yLS5CbGFja0phY2suQ29uZmlnRGF0YS5PbGRSZWdpb25D\n            b3B5QmF0dGxlVHlwZRINCgVMZXZlbBgFIAEoBRIQCghNaW5MZXZlbBgGIAEo\n            BRIQCghNYXhMZXZlbBgHIAEoBRIWCg5VbmxvY2tNYXhTY29yZRgIIAEoBRIT\n            CgtPdXJBZmZpeElkcxgJIAMoBRIiChpTZWxlY3RTdXBwb3J0QWZmaXhNYXhD\n            b3VudBgKIAEoBRIVCg1FbmVteUFmZml4SWRzGAsgAygFEhAKCFNjb3JlTWF4\n            GAwgASgFEhUKDUJhdHRsZVNjZW5lSWQYDSABKAUSFgoOU2NvcmVSZXdhcmRJ\n            ZHMYDiADKAUSDgoGRW5lcmd5GA8gASgFEhEKCVBsYXllckV4cBgQIAEoBRIU\n            CgxDaGFyYWN0ZXJFeHAYESABKAUSDgoGRHJvcElkGBIgASgFEiYKHkRpZmZp\n            Y3VsdHlTY29yZUJhdHRsZUFzc2lzdElkcxgTIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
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
