using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleSeasonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSeasonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChttZXNzYWdlL2JhdHRsZV9zZWFzb24ucHJvdG8SC3Byb3RvX2NzbXNnGhpv" + "YmplY3QvYmF0dGxlX3NlYXNvbi5wcm90byJPChRDU19HZXRTZWFzb25Nb2Rl" + "SW5mbxIQCghzZWFzb25JZBgBIAEoBRIOCgZtb2RlSWQYAiABKAUSFQoNbG9i" + "YnlfbW9kZV9pZBgDIAEoBSKHAQoUU0NfR2V0U2Vhc29uTW9kZUluZm8SEAoI" + "c2Vhc29uSWQYASABKAUSDgoGbW9kZUlkGAIgASgFEjYKEHNlYXNvbl9tb2Rl" + "X2luZm8YAyABKAsyHC5wcm90b19vYmplY3QuU2Vhc29uTW9kZUluZm8SFQoN" + "bG9iYnlfbW9kZV9pZBgEIAEoBSJUChZTQ19TZWFzb25Nb2RlTG9naW5JbmZv" + "EjoKEHNlYXNvbl9tb2RlX2luZm8YASADKAsyIC5wcm90b19vYmplY3QuU2Vh" + "c29uTW9kZUJhc2VJbmZvIooBChNTQ19TZWFzb25TZXR0bGVJbmZvEhUKDWN1" + "cl9zZWFzb25faWQYASABKAUSGAoQc2V0dGxlX3NlYXNvbl9pZBgCIAEoBRJC" + "ChJzZWFzb25fc2V0dGxlX2luZm8YAyADKAsyJi5wcm90b19vYmplY3QuU2Vh" + "c29uTW9kZVNldHRsZW1lbnRJbmZvIikKF0NTX0dhaW5MYWRkZXJUaWVyUmV3" + "YXJkEg4KBmRhbl9pZBgBIAEoBSKuAQoXU0NfR2FpbkxhZGRlclRpZXJSZXdh" + "cmQSDgoGZGFuX2lkGAEgASgFEhIKCmVycm9yX2NvZGUYAiABKAUSQAoGcmV3" + "YXJkGAMgAygLMjAucHJvdG9fY3Ntc2cuU0NfR2FpbkxhZGRlclRpZXJSZXdh" + "cmQuUmV3YXJkRW50cnkaLQoLUmV3YXJkRW50cnkSCwoDa2V5GAEgASgFEg0K" + "BXZhbHVlGAIgASgDOgI4ASIvChpDU19Db25maXJtU2Vhc29uU2V0dGxlbWVu" + "dBIRCglzZWFzb25faWQYASABKAUiwgEKGlNDX0NvbmZpcm1TZWFzb25TZXR0" + "bGVtZW50EhEKCXNlYXNvbl9pZBgBIAEoBRJYChFzZXR0bGVtZW50X3Jld2Fy" + "ZBgCIAMoCzI9LnByb3RvX2NzbXNnLlNDX0NvbmZpcm1TZWFzb25TZXR0bGVt" + "ZW50LlNldHRsZW1lbnRSZXdhcmRFbnRyeRo3ChVTZXR0bGVtZW50UmV3YXJk" + "RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASJaCh1DU19R" + "dWVyeVRhcmdldFNlYXNvblN0YXRpc3RpYxIPCgd1c2VyX2lkGAEgASgNEhEK" + "CXNlYXNvbl9pZBgCIAEoBRIVCg1sb2JieV9tb2RlX2lkGAMgASgFIrsDCh1T" + "Q19RdWVyeVRhcmdldFNlYXNvblN0YXRpc3RpYxIPCgd1c2VyX2lkGAEgASgN" + "EhEKCXNlYXNvbl9pZBgCIAEoBRIVCg1sb2JieV9tb2RlX2lkGAMgASgFEj0K" + "EXNlYXNvbl9zdGF0aXN0aWNzGAQgASgLMiIucHJvdG9fb2JqZWN0LlNlYXNv" + "blN0YXRpc3RpY3NJbmZvEkIKFnNlYXNvbl9yb2xlX3N0YXRpc3RpY3MYBSAD" + "KAsyIi5wcm90b19vYmplY3QuU2Vhc29uU3RhdGlzdGljc0luZm8SEgoKZXJy" + "b3JfY29kZRgGIAEoBRJmChdzZWFzb25fcm9sZXNfc3RhdGlzdGljcxgHIAMo" + "CzJFLnByb3RvX2NzbXNnLlNDX1F1ZXJ5VGFyZ2V0U2Vhc29uU3RhdGlzdGlj" + "LlNlYXNvblJvbGVzU3RhdGlzdGljc0VudHJ5GmAKGlNlYXNvblJvbGVzU3Rh" + "dGlzdGljc0VudHJ5EgsKA2tleRgBIAEoBRIxCgV2YWx1ZRgCIAEoCzIiLnBy" + "b3RvX29iamVjdC5TZWFzb25TdGF0aXN0aWNzSW5mbzoCOAEiLgobQ1NfUXVl" + "cnlSb2xlU2Vhc29uU3RhdGlzdGljEg8KB3JvbGVfaWQYASABKAUiQQobU0Nf" + "UXVlcnlSb2xlU2Vhc29uU3RhdGlzdGljEg8KB3JvbGVfaWQYASABKAUSEQoJ" + "d2luX2NvdW50GAQgASgFQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90" + "bzM="), new FileDescriptor[1] { ProtoObject.BattleSeasonReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(CS_GetSeasonModeInfo), CS_GetSeasonModeInfo.Parser, new string[3] { "SeasonId", "ModeId", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetSeasonModeInfo), SC_GetSeasonModeInfo.Parser, new string[4] { "SeasonId", "ModeId", "SeasonModeInfo", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SeasonModeLoginInfo), SC_SeasonModeLoginInfo.Parser, new string[1] { "SeasonModeInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SeasonSettleInfo), SC_SeasonSettleInfo.Parser, new string[3] { "CurSeasonId", "SettleSeasonId", "SeasonSettleInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainLadderTierReward), CS_GainLadderTierReward.Parser, new string[1] { "DanId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainLadderTierReward), SC_GainLadderTierReward.Parser, new string[3] { "DanId", "ErrorCode", "Reward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_ConfirmSeasonSettlement), CS_ConfirmSeasonSettlement.Parser, new string[1] { "SeasonId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ConfirmSeasonSettlement), SC_ConfirmSeasonSettlement.Parser, new string[2] { "SeasonId", "SettlementReward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_QueryTargetSeasonStatistic), CS_QueryTargetSeasonStatistic.Parser, new string[3] { "UserId", "SeasonId", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryTargetSeasonStatistic), SC_QueryTargetSeasonStatistic.Parser, new string[7] { "UserId", "SeasonId", "LobbyModeId", "SeasonStatistics", "SeasonRoleStatistics", "ErrorCode", "SeasonRolesStatistics" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_QueryRoleSeasonStatistic), CS_QueryRoleSeasonStatistic.Parser, new string[1] { "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryRoleSeasonStatistic), SC_QueryRoleSeasonStatistic.Parser, new string[2] { "RoleId", "WinCount" }, null, null, null)
		}));
	}
}
