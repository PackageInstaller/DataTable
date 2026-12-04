using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleMatchReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleMatchReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChlvYmplY3QvYmF0dGxlX21hdGNoLnByb3RvEgxwcm90b19vYmplY3QaE29i" + "amVjdC9iYXR0bGUucHJvdG8aIG9iamVjdC9iYXR0bGVfaW5maW5pdGVfcG9p" + "LnByb3RvGhpvYmplY3QvYmF0dGxlX3NlYXNvbi5wcm90bxoSb2JqZWN0L3Ry" + "b29wLnByb3RvGhFvYmplY3QvdXNlci5wcm90bxoZb2JqZWN0L2JhdHRsZV90" + "b3dlci5wcm90byLvBQoNVXNlck1hdGNoSW5mbxIxCgtiYXR0bGVfaW5mbxgB" + "IAEoCzIcLnByb3RvX29iamVjdC5Vc2VyQmF0dGxlSW5mbxJACgttb2RlX3Jl" + "Y29kZRgDIAMoCzIrLnByb3RvX29iamVjdC5Vc2VyTWF0Y2hJbmZvLk1vZGVS" + "ZWNvZGVFbnRyeRJJChB0aWVyX21vZGVfcmVjb2RlGAUgAygLMi8ucHJvdG9f" + "b2JqZWN0LlVzZXJNYXRjaEluZm8uVGllck1vZGVSZWNvZGVFbnRyeRJHCg9h" + "bGxfbWF0Y2hfc2NvcmUYBiADKAsyLi5wcm90b19vYmplY3QuVXNlck1hdGNo" + "SW5mby5BbGxNYXRjaFNjb3JlRW50cnkSOAoPbW9kZV9leHRyYV9pbmZvGAog" + "ASgLMh8ucHJvdG9fb2JqZWN0LlVzZXJNYXRjaE1vZGVJbmZvElUKFXB1bmlz" + "aDJFeHBpcmF0aW9uVGltZRgLIAMoCzI2LnByb3RvX29iamVjdC5Vc2VyTWF0" + "Y2hJbmZvLlB1bmlzaDJFeHBpcmF0aW9uVGltZUVudHJ5GlkKD01vZGVSZWNv" + "ZGVFbnRyeRILCgNrZXkYASABKAUSNQoFdmFsdWUYAiABKAsyJi5wcm90b19v" + "YmplY3QuVXNlck1vZGVTZXR0bGVtZW50UmVjb2RlOgI4ARpXChNUaWVyTW9k" + "ZVJlY29kZUVudHJ5EgsKA2tleRgBIAEoBRIvCgV2YWx1ZRgCIAEoCzIgLnBy" + "b3RvX29iamVjdC5UaWVyTW9kZUJhdHRsZUluZm86AjgBGlIKEkFsbE1hdGNo" + "U2NvcmVFbnRyeRILCgNrZXkYASABKAUSKwoFdmFsdWUYAiABKAsyHC5wcm90" + "b19vYmplY3QuTWF0Y2hTY29yZUluZm86AjgBGjwKGlB1bmlzaDJFeHBpcmF0" + "aW9uVGltZUVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEi" + "oAEKEVVzZXJNYXRjaE1vZGVJbmZvEg0KBWxldmVsGAEgASgFEjMKCXRvd2Vy" + "SW5mbxgCIAEoCzIgLnByb3RvX29iamVjdC5Vc2VyVG93ZXJNYXRjaEluZm8S" + "RwoXaW5maW5pdGVfcG9pX21hdGNoX2luZm8YAyABKAsyJi5wcm90b19vYmpl" + "Y3QuVXNlckluZmluaXRlUG9pTWF0Y2hJbmZvIrMBChNVc2VyTWF0Y2hCYXR0" + "bGVJbmZvEg0KBXN0YXRlGAIgASgFEg0KBW93bmVyGAQgASgIEj8KFXVzZXJf" + "YmFzZV9zaW1wbGVfc2hvdxgHIAEoCzIgLnByb3RvX29iamVjdC5Vc2VyQmFz" + "ZVNpbXBsZVNob3cSPQoUdXNlcl90cm9vcF9zaG93X2Jhc2UYCCABKAsyHy5w" + "cm90b19vYmplY3QuVXNlclRyb29wU2hvd0Jhc2Ui7wEKDkdhbWVCYXR0bGVU" + "ZWFtEg4KBnRlYW1JZBgBIAEoBBIzCghhbGxVc2VycxgCIAMoCzIhLnByb3Rv" + "X29iamVjdC5Vc2VyTWF0Y2hCYXR0bGVJbmZvEg4KBm1vZGVJZBgDIAEoBRIR" + "Cgl0ZWFtU3RhdGUYBCABKAUSFgoOc3RhcnRNYXRjaFRpbWUYBSABKAMSEQoJ" + "bW9kZVBhcmFtGAYgASgFEhEKCXNraXBNYXRjaBgHIAEoCBIVCg1sb2JieV9t" + "b2RlX2lkGAggASgFEg8KB3JlY3J1aXQYCSABKAgSDwoHdGVhbV91cBgKIAEo" + "CCJpChdVc2VyTWF0Y2hCYXR0bGVWaWV3SW5mbxI/ChV1c2VyX2Jhc2Vfc2lt" + "cGxlX3Nob3cYASABKAsyIC5wcm90b19vYmplY3QuVXNlckJhc2VTaW1wbGVT" + "aG93Eg0KBW93bmVyGAIgASgIIvoBChJHYW1lQmF0dGxlVGVhbVZpZXcSDwoH" + "dGVhbV9pZBgBIAEoBBIVCg1sb2JieV9tb2RlX2lkGAIgASgFEkEKCWpvaW5f" + "Y29uZBgDIAMoCzIuLnByb3RvX29iamVjdC5HYW1lQmF0dGxlVGVhbVZpZXcu" + "Sm9pbkNvbmRFbnRyeRI7Cgx0ZWFtX21lbWJlcnMYBCADKAsyJS5wcm90b19v" + "YmplY3QuVXNlck1hdGNoQmF0dGxlVmlld0luZm8SCwoDZGFuGAUgASgFGi8K" + "DUpvaW5Db25kRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4" + "ASJACg5NYXRjaFNjb3JlSW5mbxIbChNtYXRjaF9zY29yZV9ydWxlX2lkGAEg" + "ASgFEhEKCWN1cl9zY29yZRgCIAEoBSpqChBVU0VSX01BVENIX1NUQVRFEg4K" + "Ck1BVENIX05PTkUQABIRCg1NQVRDSF9QUkVQQVJFEAESEQoNVVNFUl9NQVRD" + "SElORxACEiAKHE1BVENIRURfQkFUVExFX1VTRVJfRklHSFRJTkcQAyp6ChFC" + "QVRUTEVfVEVBTV9TVEFURRIRCg1XQUlUSU5HX01BVENIEAASEwoPQkFUVExF" + "X01BVENISU5HEAESIAocTUFUQ0hFRF9CQVRUTEVfV0FJVElOR19TVEFSVBAC" + "EhsKF01BVENIRURfQkFUVExFX0ZJR0hUSU5HEAMqKwoOVklFV19URUFNX0NP" + "TkQSGQoVVklFV19URUFNX0NPTkRfREFOR0VSEABCF1oVcHgvcHJvdG8vcHJv" + "dG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[6]
		{
			BattleReflection.Descriptor,
			BattleInfinitePoiReflection.Descriptor,
			BattleSeasonReflection.Descriptor,
			TroopReflection.Descriptor,
			UserReflection.Descriptor,
			BattleTowerReflection.Descriptor
		}, new GeneratedClrTypeInfo(new Type[3]
		{
			typeof(USER_MATCH_STATE),
			typeof(BATTLE_TEAM_STATE),
			typeof(VIEW_TEAM_COND)
		}, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(UserMatchInfo), UserMatchInfo.Parser, new string[6] { "BattleInfo", "ModeRecode", "TierModeRecode", "AllMatchScore", "ModeExtraInfo", "Punish2ExpirationTime" }, null, null, new GeneratedClrTypeInfo[4]),
			new GeneratedClrTypeInfo(typeof(UserMatchModeInfo), UserMatchModeInfo.Parser, new string[3] { "Level", "TowerInfo", "InfinitePoiMatchInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserMatchBattleInfo), UserMatchBattleInfo.Parser, new string[4] { "State", "Owner", "UserBaseSimpleShow", "UserTroopShowBase" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GameBattleTeam), GameBattleTeam.Parser, new string[10] { "TeamId", "AllUsers", "ModeId", "TeamState", "StartMatchTime", "ModeParam", "SkipMatch", "LobbyModeId", "Recruit", "TeamUp" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserMatchBattleViewInfo), UserMatchBattleViewInfo.Parser, new string[2] { "UserBaseSimpleShow", "Owner" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GameBattleTeamView), GameBattleTeamView.Parser, new string[5] { "TeamId", "LobbyModeId", "JoinCond", "TeamMembers", "Dan" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MatchScoreInfo), MatchScoreInfo.Parser, new string[2] { "MatchScoreRuleId", "CurScore" }, null, null, null)
		}));
	}
}
