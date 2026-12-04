using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BattleSeasonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSeasonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZkYi9iYXR0bGVfc2Vhc29uLnByb3RvEghwcm90b19kYiKDAQoXVXNlckFs" + "bEJhdHRsZVNlYXNvbkluZm8SMQoPc2Vhc29uTW9kZUluZm9zGAEgAygLMhgu" + "cHJvdG9fZGIuU2Vhc29uTW9kZUluZm8SNQoRc2Vhc29uU2V0dGxlSW5mb3MY" + "AiADKAsyGi5wcm90b19kYi5TZWFzb25TZXR0bGVJbmZvIsMBChBTZWFzb25T" + "ZXR0bGVJbmZvEhEKCXNlYXNvbl9pZBgBIAEoBRIiChpzZWFzb25fc2V0dGxl" + "X2NvbmZpcm1fdGltZRgCIAEoAxJDCg1zZXR0bGVfcmV3YXJkGAMgAygLMiwu" + "cHJvdG9fZGIuU2Vhc29uU2V0dGxlSW5mby5TZXR0bGVSZXdhcmRFbnRyeRoz" + "ChFTZXR0bGVSZXdhcmRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiAB" + "KAM6AjgBItAECg5TZWFzb25Nb2RlSW5mbxIRCglzZWFzb25faWQYASABKAUS" + "FQoNbG9iYnlfbW9kZV9pZBgCIAEoBRINCgVzY29yZRgDIAEoAxILCgNkYW4Y" + "BCABKAUSFgoOd2lubmluZ19zdHJlYWsYByABKAUSGAoQbGFzdF9zZXR0bGVf" + "dGltZRgIIAEoAxIRCgltYXhfc2NvcmUYCiABKAMSDwoHbWF4X2RhbhgLIAEo" + "BRIZChFzZWFzb25fYmVnaW5fc2hvdxgMIAEoAxIdChVoYXNfZ2FpbmVkX2Rh" + "bl9yZXdhcmQYDSADKAUSQQoNc2V0dGxlX3Jld2FyZBgPIAMoCzIqLnByb3Rv" + "X2RiLlNlYXNvbk1vZGVJbmZvLlNldHRsZVJld2FyZEVudHJ5EiAKGGxhc3Rf" + "ZGVtb3Rpb25fY2hlY2tfdGltZRgQIAEoAxISCgpyZWNlbnRfd2luGBEgAygI" + "EjkKEXNlYXNvbl9zdGF0aXN0aWNzGBIgASgLMh4ucHJvdG9fZGIuU2Vhc29u" + "U3RhdGlzdGljc0luZm8SFQoNbGFzdF9za2lwX2RhbhgTIAEoBRIzChFzZWFz" + "b25fcm9sZV9pbmZvcxgUIAMoCzIYLnByb3RvX2RiLlNlYXNvblJvbGVJbmZv" + "EjMKEXNlYXNvbl9yYW5rX2luZm9zGBUgAygLMhgucHJvdG9fZGIuU2Vhc29u" + "UmFua0luZm8aMwoRU2V0dGxlUmV3YXJkRW50cnkSCwoDa2V5GAEgASgFEg0K" + "BXZhbHVlGAIgASgDOgI4ASJvCg5TZWFzb25Sb2xlSW5mbxIOCgZyb2xlSWQY" + "ASABKAUSEgoKYmF0dGxlVGltZRgCIAEoAxI5ChFzZWFzb25fc3RhdGlzdGlj" + "cxgDIAEoCzIeLnByb3RvX2RiLlNlYXNvblN0YXRpc3RpY3NJbmZvImwKDlNl" + "YXNvblJhbmtJbmZvEhYKDnNldHRsZW1lbnRHdWlkGAEgASgEEhAKCG9yZ1Nj" + "b3JlGAIgASgDEhAKCGN1clNjb3JlGAMgASgDEg4KBm9yZ0RhbhgEIAEoBRIO" + "CgZjdXJEYW4YBSABKAUimQMKFFNlYXNvblN0YXRpc3RpY3NJbmZvEhMKC3Rv" + "dGFsX2NvdW50GAEgASgFEhEKCW12cF9jb3VudBgCIAEoBRIRCgl3aW5fY291" + "bnQYAyABKAUSEAoIbWF4X2dvbGQYBCABKAMSTwoRYmF0dGxlX3N0YXRpc3Rp" + "Y3MYBSADKAsyNC5wcm90b19kYi5TZWFzb25TdGF0aXN0aWNzSW5mby5CYXR0" + "bGVTdGF0aXN0aWNzRW50cnkSHAoUdG90X2dyYWRlX3Njb3JlX3JhdGUYBiAB" + "KAMSHgoWdG90X2tpbGxfcm9sZV9udW1fcmF0ZRgHIAEoAxIbChN0b3RfYXNz" + "aXN0X251bV9yYXRlGAggASgDEhgKEHRvdF9nb2xkX3Blcl9taW4YCSABKAMS" + "HAoUdG90X2JlYXJfZGFtYWdlX3JhdGUYCiABKAMSFwoPdG90X2RhbWFnZV9y" + "YXRlGAsgASgDGjcKFUJhdHRsZVN0YXRpc3RpY3NFbnRyeRILCgNrZXkYASAB" + "KAUSDQoFdmFsdWUYAiABKAM6AjgBQhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZw" + "cm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(UserAllBattleSeasonInfo), UserAllBattleSeasonInfo.Parser, new string[2] { "SeasonModeInfos", "SeasonSettleInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonSettleInfo), SeasonSettleInfo.Parser, new string[3] { "SeasonId", "SeasonSettleConfirmTime", "SettleReward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SeasonModeInfo), SeasonModeInfo.Parser, new string[17]
			{
				"SeasonId", "LobbyModeId", "Score", "Dan", "WinningStreak", "LastSettleTime", "MaxScore", "MaxDan", "SeasonBeginShow", "HasGainedDanReward",
				"SettleReward", "LastDemotionCheckTime", "RecentWin", "SeasonStatistics", "LastSkipDan", "SeasonRoleInfos", "SeasonRankInfos"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SeasonRoleInfo), SeasonRoleInfo.Parser, new string[3] { "RoleId", "BattleTime", "SeasonStatistics" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonRankInfo), SeasonRankInfo.Parser, new string[5] { "SettlementGuid", "OrgScore", "CurScore", "OrgDan", "CurDan" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SeasonStatisticsInfo), SeasonStatisticsInfo.Parser, new string[11]
			{
				"TotalCount", "MvpCount", "WinCount", "MaxGold", "BattleStatistics", "TotGradeScoreRate", "TotKillRoleNumRate", "TotAssistNumRate", "TotGoldPerMin", "TotBearDamageRate",
				"TotDamageRate"
			}, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
