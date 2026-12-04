using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleMatchReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleMatchReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChptZXNzYWdlL2JhdHRsZV9tYXRjaC5wcm90bxILcHJvdG9fY3Ntc2caGW9i" + "amVjdC9iYXR0bGVfbWF0Y2gucHJvdG8aEm9iamVjdC90cm9vcC5wcm90byKD" + "AQoSQ1NfQ3JlYXRlTWF0Y2hUZWFtEg4KBm1vZGVJZBgBIAEoBRIPCgd2ZXJz" + "aW9uGAIgASgFEhEKCW1vZGVQYXJhbRgDIAEoBRIRCglza2lwTWF0Y2gYBCAB" + "KAgSFQoNbG9iYnlfbW9kZV9pZBgFIAEoBRIPCgdyZWNydWl0GAYgASgIIlMK" + "ElNDX0NyZWF0ZU1hdGNoVGVhbRIRCgllcnJvckNvZGUYASABKAUSKgoEdGVh" + "bRgCIAEoCzIcLnByb3RvX29iamVjdC5HYW1lQmF0dGxlVGVhbSIQCg5DU19D" + "YW5jZWxNYXRjaCIjCg5TQ19DYW5jZWxNYXRjaBIRCgllcnJvckNvZGUYASAB" + "KAUiYQoSQ1NfTW9kaWZ5TWF0Y2hUZWFtEg4KBm1vZGVJZBgBIAEoBRIRCglt" + "b2RlUGFyYW0YAiABKAUSEQoJc2tpcE1hdGNoGAMgASgIEhUKDWxvYmJ5X21v" + "ZGVfaWQYBCABKAUiNwoSU0NfTW9kaWZ5TWF0Y2hUZWFtEg4KBnRlYW1JZBgB" + "IAEoBBIRCgllcnJvckNvZGUYAiABKAUiIQoOQ1NfUHJlcGFyZVRlYW0SDwoH" + "cHJlcGFyZRgDIAEoCCJECg5TQ19QcmVwYXJlVGVhbRIRCgllcnJvckNvZGUY" + "ASABKAUSDgoGdGVhbUlkGAIgASgEEg8KB3ByZXBhcmUYAyABKAgiQwoVU0Nf" + "TG9naW5NYXRjaFRlYW1JbmZvEioKBHRlYW0YASABKAsyHC5wcm90b19vYmpl" + "Y3QuR2FtZUJhdHRsZVRlYW0isQEKElNDX1VwZGF0ZU1hdGNoVGVhbRIOCgZt" + "b2RlSWQYASABKAUSEQoJdGVhbVN0YXRlGAIgASgFEhEKCW1vZGVQYXJhbRgD" + "IAEoBRIqCgR0ZWFtGAQgASgLMhwucHJvdG9fb2JqZWN0LkdhbWVCYXR0bGVU" + "ZWFtEhEKCXNraXBNYXRjaBgFIAEoCBIVCg1sb2JieV9tb2RlX2lkGAYgASgF" + "Eg8KB3JlY3J1aXQYByABKAgiVQoTU0NfQWRkTWF0Y2hUZWFtVXNlchINCgVp" + "bmRleBgBIAEoBRIvCgR1c2VyGAIgASgLMiEucHJvdG9fb2JqZWN0LlVzZXJN" + "YXRjaEJhdHRsZUluZm8iKAoWU0NfUmVtb3ZlTWF0Y2hUZWFtVXNlchIOCgZ1" + "c2VySWQYASABKA0iEwoRQ1NfTGVhdmVNYXRjaFRlYW0iJgoRU0NfTGVhdmVN" + "YXRjaFRlYW0SEQoJZXJyb3JDb2RlGAEgASgFIiMKEUNTX0VudGVyTWF0Y2hU" + "ZWFtEg4KBnRlYW1JZBgBIAEoBCJSChFTQ19FbnRlck1hdGNoVGVhbRIRCgll" + "cnJvckNvZGUYASABKAUSKgoEdGVhbRgCIAEoCzIcLnByb3RvX29iamVjdC5H" + "YW1lQmF0dGxlVGVhbSIjChFDU19UaWNrVGVhbU1lbWJlchIOCgZ1c2VySWQY" + "ASABKA0iNgoRU0NfVGlja1RlYW1NZW1iZXISEQoJZXJyb3JDb2RlGAEgASgF" + "Eg4KBnVzZXJJZBgCIAEoDSKAAQobU0NfVXBkYXRlTWF0Y2hUZWFtVXNlclN0" + "YXRlEg4KBnVzZXJJZBgBIAEoDRINCgVzdGF0ZRgCIAEoBRIzCgp0cm9vcF9i" + "YXNlGAQgASgLMh8ucHJvdG9fb2JqZWN0LlVzZXJUcm9vcFNob3dCYXNlEg0K" + "BW93bmVyGAUgASgIIh4KDlNDX01hdGNoUmVzdWx0EgwKBGNvZGUYASABKAUi" + "JAoNQ1NfU3RhcnRNYXRjaBITCgtkc2FfYXJlYV9pZBgBIAEoBSI3Cg1TQ19T" + "dGFydE1hdGNoEhEKCWVycm9yQ29kZRgBIAEoBRITCgtkc2FfYXJlYV9pZBgC" + "IAEoBSIYChZDU19FeGl0Vmlld1B1Ymxpc2hUZWFtItYBChFDU19HZXRQdWJs" + "aXNoVGVhbRINCgVjb3VudBgBIAEoBRIVCg1sb2JieV9tb2RlX2lkGAIgASgF" + "Ej8KCWpvaW5fY29uZBgDIAMoCzIsLnByb3RvX2NzbXNnLkNTX0dldFB1Ymxp" + "c2hUZWFtLkpvaW5Db25kRW50cnkSEAoIc29ydF93YXkYBCABKAUSFwoPbG9i" + "YnlfbW9kZV9saXN0GAUgAygFGi8KDUpvaW5Db25kRW50cnkSCwoDa2V5GAEg" + "ASgFEg0KBXZhbHVlGAIgASgFOgI4ASKHAQoRU0NfR2V0UHVibGlzaFRlYW0S" + "DQoFY291bnQYASABKAUSFQoNbG9iYnlfbW9kZV9pZBgCIAEoBRIzCgl0ZWFt" + "X2xpc3QYAyADKAsyIC5wcm90b19vYmplY3QuR2FtZUJhdHRsZVRlYW1WaWV3" + "EhcKD2xvYmJ5X21vZGVfbGlzdBgFIAMoBSJPChhTQ19VcGRhdGVWaWV3UHVi" + "bGlzaFRlYW0SMwoJdGVhbV9saXN0GAMgAygLMiAucHJvdG9fb2JqZWN0Lkdh" + "bWVCYXR0bGVUZWFtVmlldyKYAQoVU0NfRGVsVmlld1B1Ymxpc2hUZWFtEksK" + "DnRlYW1faWRfMl9jb2RlGAMgAygLMjMucHJvdG9fY3Ntc2cuU0NfRGVsVmll" + "d1B1Ymxpc2hUZWFtLlRlYW1JZDJDb2RlRW50cnkaMgoQVGVhbUlkMkNvZGVF" + "bnRyeRILCgNrZXkYASABKAQSDQoFdmFsdWUYAiABKAU6AjgBIn8KDkNTX1B1" + "Ymxpc2hUZWFtEjwKCWpvaW5fY29uZBgDIAMoCzIpLnByb3RvX2NzbXNnLkNT" + "X1B1Ymxpc2hUZWFtLkpvaW5Db25kRW50cnkaLwoNSm9pbkNvbmRFbnRyeRIL" + "CgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIiQKDlNDX1B1Ymxpc2hU" + "ZWFtEhIKCmVycm9yX2NvZGUYASABKAUiEAoOQ1NfUHVsbE9mZlRlYW0iJAoO" + "U0NfUHVsbE9mZlRlYW0SEgoKZXJyb3JfY29kZRgBIAEoBSIpChdDU19FbnRl" + "clRlYW1SZWNydWl0bWVudBIOCgZ0ZWFtSWQYASABKARCFloUcHgvcHJvdG8v" + "cHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[2]
		{
			ProtoObject.BattleMatchReflection.Descriptor,
			ProtoObject.TroopReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[32]
		{
			new GeneratedClrTypeInfo(typeof(CS_CreateMatchTeam), CS_CreateMatchTeam.Parser, new string[6] { "ModeId", "Version", "ModeParam", "SkipMatch", "LobbyModeId", "Recruit" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CreateMatchTeam), SC_CreateMatchTeam.Parser, new string[2] { "ErrorCode", "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_CancelMatch), CS_CancelMatch.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CancelMatch), SC_CancelMatch.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ModifyMatchTeam), CS_ModifyMatchTeam.Parser, new string[4] { "ModeId", "ModeParam", "SkipMatch", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ModifyMatchTeam), SC_ModifyMatchTeam.Parser, new string[2] { "TeamId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PrepareTeam), CS_PrepareTeam.Parser, new string[1] { "Prepare" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PrepareTeam), SC_PrepareTeam.Parser, new string[3] { "ErrorCode", "TeamId", "Prepare" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LoginMatchTeamInfo), SC_LoginMatchTeamInfo.Parser, new string[1] { "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateMatchTeam), SC_UpdateMatchTeam.Parser, new string[7] { "ModeId", "TeamState", "ModeParam", "Team", "SkipMatch", "LobbyModeId", "Recruit" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AddMatchTeamUser), SC_AddMatchTeamUser.Parser, new string[2] { "Index", "User" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RemoveMatchTeamUser), SC_RemoveMatchTeamUser.Parser, new string[1] { "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LeaveMatchTeam), CS_LeaveMatchTeam.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LeaveMatchTeam), SC_LeaveMatchTeam.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_EnterMatchTeam), CS_EnterMatchTeam.Parser, new string[1] { "TeamId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_EnterMatchTeam), SC_EnterMatchTeam.Parser, new string[2] { "ErrorCode", "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_TickTeamMember), CS_TickTeamMember.Parser, new string[1] { "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_TickTeamMember), SC_TickTeamMember.Parser, new string[2] { "ErrorCode", "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateMatchTeamUserState), SC_UpdateMatchTeamUserState.Parser, new string[4] { "UserId", "State", "TroopBase", "Owner" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_MatchResult), SC_MatchResult.Parser, new string[1] { "Code" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_StartMatch), CS_StartMatch.Parser, new string[1] { "DsaAreaId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_StartMatch), SC_StartMatch.Parser, new string[2] { "ErrorCode", "DsaAreaId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ExitViewPublishTeam), CS_ExitViewPublishTeam.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetPublishTeam), CS_GetPublishTeam.Parser, new string[5] { "Count", "LobbyModeId", "JoinCond", "SortWay", "LobbyModeList" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_GetPublishTeam), SC_GetPublishTeam.Parser, new string[4] { "Count", "LobbyModeId", "TeamList", "LobbyModeList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateViewPublishTeam), SC_UpdateViewPublishTeam.Parser, new string[1] { "TeamList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DelViewPublishTeam), SC_DelViewPublishTeam.Parser, new string[1] { "TeamId2Code" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_PublishTeam), CS_PublishTeam.Parser, new string[1] { "JoinCond" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_PublishTeam), SC_PublishTeam.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PullOffTeam), CS_PullOffTeam.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PullOffTeam), SC_PullOffTeam.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_EnterTeamRecruitment), CS_EnterTeamRecruitment.Parser, new string[1] { "TeamId" }, null, null, null)
		}));
	}
}
