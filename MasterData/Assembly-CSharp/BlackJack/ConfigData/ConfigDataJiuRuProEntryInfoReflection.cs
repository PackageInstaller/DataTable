using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSml1UnVQcm9FbnRyeUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIoIGChtDb25maWdEYXRhSml1UnVQcm9FbnRyeUluZm8S\n            CgoCSUQYAiABKAUSOAoOTGltaXRlZENhcmVlcnMYAyADKA4yIC5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEjUKDExpbWl0ZWRTaWducxgEIAMo\n            DjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhIUCgxHbG9iYWxS\n            dWxlSWQYBSABKAUSFQoNTm9ybWFsR3JvdXBJZBgGIAEoBRIXCg9JbmZpbml0\n            eUdyb3VwSWQYByABKAUSGgoSQmF0dGxlU2NlbmVHcm91cElkGAggASgFEhQK\n            DEFmZml4R3JvdXBJZBgJIAEoBRJACg5KdW1wUm91bmRJbmZvcxgKIAMoCzIo\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkpSUHJvSnVtcFJvdW5kSW5mbxI+Cg1K\n            dW1wRGllZEluZm9zGAsgAygLMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSlJQ\n            cm9KdW1wRGllZEluZm8SRAoSSnVtcFJvdW5kSGFyZEluZm9zGAwgAygLMigu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuSlJQcm9KdW1wUm91bmRJbmZvEkIKEUp1\n            bXBEaWVkSGFyZEluZm9zGA0gAygLMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            SlJQcm9KdW1wRGllZEluZm8SGQoRUmFua1Jld2FyZEdyb3VwSWQYDiABKAUS\n            OAoGRVNUeXBlGA8gASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBT\n            ZXBhcmF0b3JUeXBlEhcKD0JnTWF4TGV2ZWxDb3VudBgQIAEoBRIgChhMZXZl\n            bERpZmZpY3VsdHlEZXNjUGFyYW0YESABKAUSEgoKTmFtZVN0cktleRgSIAEo\n            CRIbChNDaGFsbGVuZ2VEZXNjU3RyS2V5GBMgASgJEiEKGUxldmVsRGlmZmlj\n            dWx0eURlc2NTdHJLZXkYFCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProEntryInfo), ConfigDataJiuRuProEntryInfo.Parser, new string[19]
			{
				"ID", "LimitedCareers", "LimitedSigns", "GlobalRuleId", "NormalGroupId", "InfinityGroupId", "BattleSceneGroupId", "AffixGroupId", "JumpRoundInfos", "JumpDiedInfos",
				"JumpRoundHardInfos", "JumpDiedHardInfos", "RankRewardGroupId", "ESType", "BgMaxLevelCount", "LevelDifficultyDescParam", "NameStrKey", "ChallengeDescStrKey", "LevelDifficultyDescStrKey"
			}, null, null, null)
		}));
	}
}
