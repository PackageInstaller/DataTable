using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRtZXNzYWdlL2JhdHRsZS5wcm90bxILcHJvdG9fY3Ntc2caGG1lc3NhZ2Uv" + "ZXJyb3JfY29kZS5wcm90bxoTb2JqZWN0L2JhdHRsZS5wcm90bxoSb2JqZWN0" + "L3Ryb29wLnByb3RvGhFvYmplY3QvdXNlci5wcm90byJ2ChNDU19DcmVhdGVC" + "YXR0bGVSb29tEi0KBnBhcmFtcxgIIAEoCzIdLnByb3RvX29iamVjdC5DcmVh" + "dGVSb29tUGFyYW0SMAoQaW52YWxpZFBhcnNlQ29kZRgKIAEoDjIWLnByb3Rv" + "X2NzbXNnLkVycm9yQ29kZSJUChNTQ19DcmVhdGVCYXR0bGVSb29tEhEKCWVy" + "cm9yQ29kZRgBIAEoBRIqCgRyb29tGAIgASgLMhwucHJvdG9fb2JqZWN0Lkdh" + "bWVCYXR0bGVSb29tInYKE0NTX01vZGlmeUJhdHRsZVJvb20SLQoGcGFyYW1z" + "GAggASgLMh0ucHJvdG9fb2JqZWN0LkNyZWF0ZVJvb21QYXJhbRIwChBpbnZh" + "bGlkUGFyc2VDb2RlGAogASgOMhYucHJvdG9fY3Ntc2cuRXJyb3JDb2RlIjgK" + "E1NDX01vZGlmeUJhdHRsZVJvb20SDgoGcm9vbUlkGAEgASgNEhEKCWVycm9y" + "Q29kZRgCIAEoBSJgCg5DU19TdGFydEJhdHRsZRIOCgZyb29tSWQYASABKA0S" + "LgoGcGFyYW1zGAIgASgLMh4ucHJvdG9fb2JqZWN0LlN0YXJ0QmF0dGxlUGFy" + "YW0SDgoGZmlsbEFpGAMgASgIIiMKDlNDX1N0YXJ0QmF0dGxlEhEKCWVycm9y" + "Q29kZRgBIAEoBSLKAQoSU0NfQWxsb3dKb2luQmF0dGxlEg4KBmRzQWRkchgB" + "IAEoCRIQCghiYXR0bGVJZBgCIAEoBRINCgVtYXBJZBgDIAEoBRIUCgxleHRl" + "bmRNb2RlSWQYBCABKAUSEQoJcmVjb25uZWN0GAUgASgIEhEKCXJvb21fdHlw" + "ZRgGIAEoBRIRCglzcGVjdGF0b3IYByABKAgSNAoIYWxsVXNlcnMYCiADKAsy" + "Ii5wcm90b19vYmplY3QuVXNlckJhdHRsZVNpbXBsZVNob3ciIgoQQ1NfUHJl" + "cGFyZUJhdHRsZRIOCgZyb29tSWQYASABKA0iNQoQU0NfUHJlcGFyZUJhdHRs" + "ZRIRCgllcnJvckNvZGUYASABKAUSDgoGcm9vbUlkGAIgASgNIigKFkNTX0Nh" + "bmNlbFByZXBhcmVCYXR0bGUSDgoGcm9vbUlkGAEgASgEIjsKFlNDX0NhbmNl" + "bFByZXBhcmVCYXR0bGUSEQoJZXJyb3JDb2RlGAEgASgFEg4KBnJvb21JZBgC" + "IAEoDSJeChZTQ19Mb2dpbkJhdHRsZVJvb21JbmZvEioKBHJvb20YASABKAsy" + "HC5wcm90b19vYmplY3QuR2FtZUJhdHRsZVJvb20SGAoQZHNFbnRyeUZvcmJp" + "ZGRlbhgCIAEoCCJHChFDU19WaWV3QmF0dGxlUm9vbRISCgpzdGFydEluZGV4" + "GAEgASgFEg0KBWNvdW50GAIgASgFEg8KB3Jvb21faWQYAyABKAUikAEKEVND" + "X1ZpZXdCYXR0bGVSb29tEjIKBHJvb20YASADKAsyJC5wcm90b19vYmplY3Qu" + "R2FtZUJhdHRsZVJvb21PdmVydmlldxISCgpzdGFydEluZGV4GAIgASgFEg0K" + "BWNvdW50GAMgASgFEhMKC3RvdGFsX2NvdW50GAQgASgFEg8KB3Jvb21faWQY" + "BSABKAUiFwoVQ1NfRXhpdFZpZXdCYXR0bGVSb29tIikKF1NDX1JlbW92ZVZp" + "ZXdCYXR0bGVSb29tEg4KBnJvb21JZBgBIAMoDSJNChdTQ19VcGRhdGVWaWV3" + "QmF0dGxlUm9vbRIyCgRyb29tGAEgAygLMiQucHJvdG9fb2JqZWN0LkdhbWVC" + "YXR0bGVSb29tT3ZlcnZpZXciJAoSQ1NfRW50ZXJCYXR0bGVSb29tEg4KBnJv" + "b21JZBgBIAEoDSJTChJTQ19FbnRlckJhdHRsZVJvb20SEQoJZXJyb3JDb2Rl" + "GAEgASgFEioKBHJvb20YAiABKAsyHC5wcm90b19vYmplY3QuR2FtZUJhdHRs" + "ZVJvb20iJgoSQ1NfRXhjaGFuZ2VSb29tUG9zEhAKCHBvc0luZGV4GAEgASgF" + "ImoKElNDX0V4Y2hhbmdlUm9vbVBvcxIRCgllcnJvckNvZGUYASABKAUSFgoO" + "bGF1bmNoUG9zSW5kZXgYAiABKAUSFgoOdGFyZ2V0UG9zSW5kZXgYAyABKAUS" + "EQoJdGltZUxpbWl0GAQgASgDIkIKGUNTX0NvbmZpcm1FeGNoYW5nZVJvb21Q" + "b3MSFgoObGF1bmNoUG9zSW5kZXgYASABKAUSDQoFYWdyZWUYAiABKAgiVQoZ" + "U0NfQ29uZmlybUV4Y2hhbmdlUm9vbVBvcxIWCg5sYXVuY2hQb3NJbmRleBgB" + "IAEoBRIRCgllcnJvckNvZGUYAiABKAUSDQoFYWdyZWUYAyABKAgiQQoTU0Nf" + "VXBkYXRlQmF0dGxlUm9vbRIqCgRyb29tGAEgASgLMhwucHJvdG9fb2JqZWN0" + "LkdhbWVCYXR0bGVSb29tIocBChhTQ19VcGRhdGVCYXR0bGVSb29tVXNlcnMS" + "MgoIYWxsVXNlcnMYAiADKAsyIC5wcm90b19vYmplY3QuVXNlckJhdHRsZVNo" + "b3dJbmZvEjcKDWFsbF9zcGVjdGF0b3IYAyADKAsyIC5wcm90b19vYmplY3Qu" + "VXNlckJhdHRsZVNob3dJbmZvIiYKEkNTX0xlYXZlQmF0dGxlUm9vbRIQCghy" + "ZXRMb2JieRgBIAEoCCI5ChJTQ19MZWF2ZUJhdHRsZVJvb20SEQoJZXJyb3JD" + "b2RlGAEgASgFEhAKCHJldExvYmJ5GAIgASgIIjsKEUNTX1RpY2tSb29tTWVt" + "YmVyEg4KBnVzZXJJZBgBIAEoBBIWCg5kaXNhbGxvd19lbnRlchgCIAEoCCJO" + "ChFTQ19UaWNrUm9vbU1lbWJlchIRCgllcnJvckNvZGUYASABKAUSDgoGdXNl" + "cklkGAIgASgEEhYKDmRpc2FsbG93X2VudGVyGAMgASgIImIKEVNDX1Jvb21T" + "ZXR0bGVtZW50EhYKDnNldHRsZW1lbnRHdWlkGAEgASgEEjUKD3Jvb21fc2V0" + "dGxlbWVudBgCIAEoCzIcLnByb3RvX29iamVjdC5Sb29tU2V0dGxlbWVudCJB" + "ChFDU19TZXR0bGVtZW50TGlrZRIUCgx0YXJnZXRVc2VySWQYASABKAQSFgoO" + "c2V0dGxlbWVudEd1aWQYAiABKAQiTgoRU0NfU2V0dGxlbWVudExpa2USFAoM" + "dGFyZ2V0VXNlcklkGAEgASgEEhAKCHVzZXJOYW1lGAIgASgJEhEKCWVycm9y" + "Q29kZRgDIAEoBSIwCg1DU19BbGxvdFJvYm90Eg0KBWluZGV4GAEgASgFEhAK" + "CGFpQ29uZklkGAIgASgFIkMKDVNDX0FsbG90Um9ib3QSDQoFaW5kZXgYASAB" + "KAUSEAoIYWlDb25mSWQYAiABKAUSEQoJZXJyb3JDb2RlGAMgASgFIiQKE0NT" + "X1JlbW92ZUFsbG90Um9ib3QSDQoFaW5kZXgYASABKAUiNwoTU0NfUmVtb3Zl" + "QWxsb3RSb2JvdBINCgVpbmRleBgBIAEoBRIRCgllcnJvckNvZGUYAiABKAUi" + "OQoQQ1NfUGFzc01vZGVHdWlkZRIOCgZtb2RlSWQYASABKAUSFQoNbG9iYnlf" + "bW9kZV9pZBgCIAEoBSKbAQoaQ1NfUXVlcnlQZXJmb3JtYW5jZUhpc3RvcnkS" + "DgoGdXNlcklkGAEgASgNEg4KBm1vZGVJZBgCIAEoBRISCgpzdGFydEluZGV4" + "GAMgASgFEhAKCGVuZEluZGV4GAQgASgFEhUKDWxvYmJ5X21vZGVfaWQYBSAB" + "KAUSIAoYZ2FtZV9tb2RlX2xvYmJ5X2dyb3VwX2lkGAYgASgFIt8BChpTQ19R" + "dWVyeVBlcmZvcm1hbmNlSGlzdG9yeRIOCgZ1c2VySWQYASABKA0SDgoGbW9k" + "ZUlkGAIgASgFEhIKCnN0YXJ0SW5kZXgYAyABKAUSEAoIZW5kSW5kZXgYBCAB" + "KAUSEgoKdG90YWxDb3VudBgFIAEoBRIxCgdoaXN0b3J5GAYgAygLMiAucHJv" + "dG9fb2JqZWN0LlNldHRsZW1lbnRCYXNlU2hvdxISCgplcnJvcl9jb2RlGAcg" + "ASgFEiAKGGdhbWVfbW9kZV9sb2JieV9ncm91cF9pZBgIIAEoBSJCChhDU19R" + "dWVyeVNldHRsZW1lbnREZXRhaWwSDgoGdXNlcklkGAEgASgNEhYKDnNldHRs" + "ZW1lbnRHdWlkGAIgASgEIo0BChhTQ19RdWVyeVNldHRsZW1lbnREZXRhaWwS" + "DgoGdXNlcklkGAEgASgNEhYKDnNldHRsZW1lbnRHdWlkGAIgASgEEjUKD3Jv" + "b21fc2V0dGxlbWVudBgDIAEoCzIcLnByb3RvX29iamVjdC5Sb29tU2V0dGxl" + "bWVudBISCgplcnJvcl9jb2RlGAQgASgFIiwKHUNTX0JhdHRsZVNldHRsZVBy" + "b2hpYml0ZWRWaWV3EgsKA2JhbhgBIAEoCCJACh1TQ19CYXR0bGVTZXR0bGVQ" + "cm9oaWJpdGVkVmlldxILCgNiYW4YASABKAgSEgoKZXJyb3JfY29kZRgCIAEo" + "BSI9ChNDU19FbnRlck9mZmxpbmVNb2RlEg8KB21vZGVfaWQYASABKAUSFQoN" + "bG9iYnlfbW9kZV9pZBgCIAEoBSJRChNTQ19FbnRlck9mZmxpbmVNb2RlEg8K" + "B21vZGVfaWQYASABKAUSEgoKZXJyb3JfY29kZRgCIAEoBRIVCg1sb2JieV9t" + "b2RlX2lkGAMgASgFIhQKEkNTX0V4aXRPZmZsaW5lTW9kZSJUChtTQ19TcGVj" + "dGF0b3JzUm9vbVNldHRsZW1lbnQSNQoPcm9vbV9zZXR0bGVtZW50GAIgASgL" + "MhwucHJvdG9fb2JqZWN0LlJvb21TZXR0bGVtZW50IisKFENTX1NldFVzZXJQ" + "b3dlckxldmVsEhMKC3Bvd2VyX2xldmVsGAEgASgFIj8KFFNDX1NldFVzZXJQ" + "b3dlckxldmVsEhMKC3Bvd2VyX2xldmVsGAEgASgFEhIKCmVycm9yX2NvZGUY" + "AiABKAUiOAoYQ1NfVXBkYXRlVXNlckRvd25sb2FkTWFwEhwKFHdhaXRpbmdf" + "ZG93bmxvYWRfbWFwGAEgAygFIqsBChhDU19DcmVhdGVSb2JvdEJhdHRsZVJv" + "b20SLQoGcGFyYW1zGAEgASgLMh0ucHJvdG9fb2JqZWN0LkNyZWF0ZVJvb21Q" + "YXJhbRIxCgtiYXR0bGVfaW5mbxgCIAEoCzIcLnByb3RvX29iamVjdC5Vc2Vy" + "QmF0dGxlSW5mbxItCgxyb2JvdF90cm9vcHMYAyADKAsyFy5wcm90b19vYmpl" + "Y3QuVXNlclRyb29wIi4KGFNDX0NyZWF0ZVJvYm90QmF0dGxlUm9vbRISCgpl" + "cnJvcl9jb2RlGAEgASgFIkMKE1NDX0Rvd25sb2FkTG9iYnlSZXMSFQoNbG9i" + "YnlfbW9kZV9pZBgBIAEoBRIVCg1ub3RpZnlfbWFwX2lkGAIgASgFQhZaFHB4" + "L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[4]
		{
			ErrorCodeReflection.Descriptor,
			ProtoObject.BattleReflection.Descriptor,
			ProtoObject.TroopReflection.Descriptor,
			ProtoObject.UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[53]
		{
			new GeneratedClrTypeInfo(typeof(CS_CreateBattleRoom), CS_CreateBattleRoom.Parser, new string[2] { "Params", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CreateBattleRoom), SC_CreateBattleRoom.Parser, new string[2] { "ErrorCode", "Room" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ModifyBattleRoom), CS_ModifyBattleRoom.Parser, new string[2] { "Params", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ModifyBattleRoom), SC_ModifyBattleRoom.Parser, new string[2] { "RoomId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_StartBattle), CS_StartBattle.Parser, new string[3] { "RoomId", "Params", "FillAi" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_StartBattle), SC_StartBattle.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AllowJoinBattle), SC_AllowJoinBattle.Parser, new string[8] { "DsAddr", "BattleId", "MapId", "ExtendModeId", "Reconnect", "RoomType", "Spectator", "AllUsers" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PrepareBattle), CS_PrepareBattle.Parser, new string[1] { "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PrepareBattle), SC_PrepareBattle.Parser, new string[2] { "ErrorCode", "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_CancelPrepareBattle), CS_CancelPrepareBattle.Parser, new string[1] { "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CancelPrepareBattle), SC_CancelPrepareBattle.Parser, new string[2] { "ErrorCode", "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LoginBattleRoomInfo), SC_LoginBattleRoomInfo.Parser, new string[2] { "Room", "DsEntryForbidden" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ViewBattleRoom), CS_ViewBattleRoom.Parser, new string[3] { "StartIndex", "Count", "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ViewBattleRoom), SC_ViewBattleRoom.Parser, new string[5] { "Room", "StartIndex", "Count", "TotalCount", "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ExitViewBattleRoom), CS_ExitViewBattleRoom.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RemoveViewBattleRoom), SC_RemoveViewBattleRoom.Parser, new string[1] { "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateViewBattleRoom), SC_UpdateViewBattleRoom.Parser, new string[1] { "Room" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_EnterBattleRoom), CS_EnterBattleRoom.Parser, new string[1] { "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_EnterBattleRoom), SC_EnterBattleRoom.Parser, new string[2] { "ErrorCode", "Room" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ExchangeRoomPos), CS_ExchangeRoomPos.Parser, new string[1] { "PosIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ExchangeRoomPos), SC_ExchangeRoomPos.Parser, new string[4] { "ErrorCode", "LaunchPosIndex", "TargetPosIndex", "TimeLimit" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ConfirmExchangeRoomPos), CS_ConfirmExchangeRoomPos.Parser, new string[2] { "LaunchPosIndex", "Agree" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ConfirmExchangeRoomPos), SC_ConfirmExchangeRoomPos.Parser, new string[3] { "LaunchPosIndex", "ErrorCode", "Agree" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateBattleRoom), SC_UpdateBattleRoom.Parser, new string[1] { "Room" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateBattleRoomUsers), SC_UpdateBattleRoomUsers.Parser, new string[2] { "AllUsers", "AllSpectator" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LeaveBattleRoom), CS_LeaveBattleRoom.Parser, new string[1] { "RetLobby" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LeaveBattleRoom), SC_LeaveBattleRoom.Parser, new string[2] { "ErrorCode", "RetLobby" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_TickRoomMember), CS_TickRoomMember.Parser, new string[2] { "UserId", "DisallowEnter" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_TickRoomMember), SC_TickRoomMember.Parser, new string[3] { "ErrorCode", "UserId", "DisallowEnter" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RoomSettlement), SC_RoomSettlement.Parser, new string[2] { "SettlementGuid", "RoomSettlement" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SettlementLike), CS_SettlementLike.Parser, new string[2] { "TargetUserId", "SettlementGuid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SettlementLike), SC_SettlementLike.Parser, new string[3] { "TargetUserId", "UserName", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_AllotRobot), CS_AllotRobot.Parser, new string[2] { "Index", "AiConfId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AllotRobot), SC_AllotRobot.Parser, new string[3] { "Index", "AiConfId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RemoveAllotRobot), CS_RemoveAllotRobot.Parser, new string[1] { "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RemoveAllotRobot), SC_RemoveAllotRobot.Parser, new string[2] { "Index", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PassModeGuide), CS_PassModeGuide.Parser, new string[2] { "ModeId", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_QueryPerformanceHistory), CS_QueryPerformanceHistory.Parser, new string[6] { "UserId", "ModeId", "StartIndex", "EndIndex", "LobbyModeId", "GameModeLobbyGroupId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryPerformanceHistory), SC_QueryPerformanceHistory.Parser, new string[8] { "UserId", "ModeId", "StartIndex", "EndIndex", "TotalCount", "History", "ErrorCode", "GameModeLobbyGroupId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_QuerySettlementDetail), CS_QuerySettlementDetail.Parser, new string[2] { "UserId", "SettlementGuid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QuerySettlementDetail), SC_QuerySettlementDetail.Parser, new string[4] { "UserId", "SettlementGuid", "RoomSettlement", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_BattleSettleProhibitedView), CS_BattleSettleProhibitedView.Parser, new string[1] { "Ban" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BattleSettleProhibitedView), SC_BattleSettleProhibitedView.Parser, new string[2] { "Ban", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_EnterOfflineMode), CS_EnterOfflineMode.Parser, new string[2] { "ModeId", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_EnterOfflineMode), SC_EnterOfflineMode.Parser, new string[3] { "ModeId", "ErrorCode", "LobbyModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ExitOfflineMode), CS_ExitOfflineMode.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SpectatorsRoomSettlement), SC_SpectatorsRoomSettlement.Parser, new string[1] { "RoomSettlement" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SetUserPowerLevel), CS_SetUserPowerLevel.Parser, new string[1] { "PowerLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SetUserPowerLevel), SC_SetUserPowerLevel.Parser, new string[2] { "PowerLevel", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UpdateUserDownloadMap), CS_UpdateUserDownloadMap.Parser, new string[1] { "WaitingDownloadMap" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_CreateRobotBattleRoom), CS_CreateRobotBattleRoom.Parser, new string[3] { "Params", "BattleInfo", "RobotTroops" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CreateRobotBattleRoom), SC_CreateRobotBattleRoom.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DownloadLobbyRes), SC_DownloadLobbyRes.Parser, new string[2] { "LobbyModeId", "NotifyMapId" }, null, null, null)
		}));
	}
}
