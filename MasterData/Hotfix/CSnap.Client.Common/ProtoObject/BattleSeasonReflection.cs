using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleSeasonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSeasonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpvYmplY3QvYmF0dGxlX3NlYXNvbi5wcm90bxIMcHJvdG9fb2JqZWN0IukB" + "Cg5TZWFzb25Nb2RlSW5mbxIQCghzZWFzb25JZBgBIAEoBRIVCg1sb2JieV9t" + "b2RlX2lkGAIgASgFEhIKCnRvdGFsQ291bnQYAyABKAUSDQoFc2NvcmUYBCAB" + "KAMSNwoRc2Vhc29uX3JhbmtfaW5mb3MYBSADKAsyHC5wcm90b19vYmplY3Qu" + "U2Vhc29uUmFua0luZm8SCwoDZGFuGAYgASgFEh0KFWhhc19nYWluZWRfZGFu" + "X3Jld2FyZBgHIAMoBRIPCgdtYXhfZGFuGAggASgFEhUKDWxhc3Rfc2tpcF9k" + "YW4YEyABKAUiwgEKGFNlYXNvbk1vZGVTZXR0bGVtZW50SW5mbxJPCg1zZXR0" + "bGVfcmV3YXJkGAEgAygLMjgucHJvdG9fb2JqZWN0LlNlYXNvbk1vZGVTZXR0" + "bGVtZW50SW5mby5TZXR0bGVSZXdhcmRFbnRyeRIPCgdvcmdfZGFuGAIgASgF" + "Eg8KB2N1cl9kYW4YAyABKAUaMwoRU2V0dGxlUmV3YXJkRW50cnkSCwoDa2V5" + "GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASKYAQoOU2Vhc29uUmFua0luZm8S" + "FgoOc2V0dGxlbWVudEd1aWQYASABKAQSEAoIb3JnU2NvcmUYAiABKAMSEAoI" + "Y3VyU2NvcmUYAyABKAMSDgoGb3JnRGFuGAQgASgFEg4KBmN1ckRhbhgFIAEo" + "BRINCgVtYXBJZBgGIAEoBRILCgNtdnAYByABKAgSDgoGcmVzdWx0GAggASgF" + "IpgBChJUaWVyTW9kZUJhdHRsZUluZm8SDwoHbW9kZV9pZBgCIAEoBRITCgt0" + "b3RhbF9jb3VudBgDIAEoBRINCgVzY29yZRgEIAEoAxILCgNkYW4YBiABKAUS" + "FQoNbG9iYnlfbW9kZV9pZBgHIAEoBRISCgpyZWNlbnRfd2luGAggAygIEhUK" + "DWxhc3Rfc2tpcF9kYW4YEyABKAUiagoSU2Vhc29uTW9kZUJhc2VJbmZvEg8K" + "B21vZGVfaWQYASABKAUSDQoFc2NvcmUYAiABKAMSFQoNbG9iYnlfbW9kZV9p" + "ZBgDIAEoBRIdChVoYXNfZ2FpbmVkX2Rhbl9yZXdhcmQYBCADKAUinQMKFFNl" + "YXNvblN0YXRpc3RpY3NJbmZvEhMKC3RvdGFsX2NvdW50GAEgASgFEhEKCW12" + "cF9jb3VudBgCIAEoBRIRCgl3aW5fY291bnQYAyABKAUSEAoIbWF4X2dvbGQY" + "BCABKAMSUwoRYmF0dGxlX3N0YXRpc3RpY3MYBSADKAsyOC5wcm90b19vYmpl" + "Y3QuU2Vhc29uU3RhdGlzdGljc0luZm8uQmF0dGxlU3RhdGlzdGljc0VudHJ5" + "EhwKFHRvdF9ncmFkZV9zY29yZV9yYXRlGAYgASgDEh4KFnRvdF9raWxsX3Jv" + "bGVfbnVtX3JhdGUYByABKAMSGwoTdG90X2Fzc2lzdF9udW1fcmF0ZRgIIAEo" + "AxIYChB0b3RfZ29sZF9wZXJfbWluGAkgASgDEhwKFHRvdF9iZWFyX2RhbWFn" + "ZV9yYXRlGAogASgDEhcKD3RvdF9kYW1hZ2VfcmF0ZRgLIAEoAxo3ChVCYXR0" + "bGVTdGF0aXN0aWNzRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgD" + "OgI4AUIXWhVweC9wcm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(SeasonModeInfo), SeasonModeInfo.Parser, new string[9] { "SeasonId", "LobbyModeId", "TotalCount", "Score", "SeasonRankInfos", "Dan", "HasGainedDanReward", "MaxDan", "LastSkipDan" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonModeSettlementInfo), SeasonModeSettlementInfo.Parser, new string[3] { "SettleReward", "OrgDan", "CurDan" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SeasonRankInfo), SeasonRankInfo.Parser, new string[8] { "SettlementGuid", "OrgScore", "CurScore", "OrgDan", "CurDan", "MapId", "Mvp", "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TierModeBattleInfo), TierModeBattleInfo.Parser, new string[7] { "ModeId", "TotalCount", "Score", "Dan", "LobbyModeId", "RecentWin", "LastSkipDan" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonModeBaseInfo), SeasonModeBaseInfo.Parser, new string[4] { "ModeId", "Score", "LobbyModeId", "HasGainedDanReward" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonStatisticsInfo), SeasonStatisticsInfo.Parser, new string[11]
			{
				"TotalCount", "MvpCount", "WinCount", "MaxGold", "BattleStatistics", "TotGradeScoreRate", "TotKillRoleNumRate", "TotAssistNumRate", "TotGoldPerMin", "TotBearDamageRate",
				"TotDamageRate"
			}, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
