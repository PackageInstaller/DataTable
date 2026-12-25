using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class TeamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TeamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpUZWFtLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byJ6Cg1UZWFtQ3JlYXRlUmVxEhgKEEdhbWVGdW5j\r\n            dGlvblR5cGUYASABKAUSEQoJU2VjdGlvbklkGAIgASgFEjwKB1NldHRpbmcY\r\n            AyABKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvVGVhbVNl\r\n            dHRpbmciUwoNVGVhbUNyZWF0ZUFjaxIOCgZSZXN1bHQYASABKAUSMgoEVGVh\r\n            bRgCIAEoCzIkLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9UZWFt\r\n            Ik0KC1RlYW1WaWV3UmVxEhgKEEdhbWVGdW5jdGlvblR5cGUYASABKAUSEQoJ\r\n            Q2hhcHRlcklkGAIgASgFEhEKCVNlY3Rpb25JZBgDIAEoBSJSCgtUZWFtVmll\r\n            d0FjaxIOCgZSZXN1bHQYASABKAUSMwoFVGVhbXMYAiADKAsyJC5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvVGVhbSI/ChBUZWFtQXV0b01hdGNo\r\n            UmVxEhgKEEdhbWVGdW5jdGlvblR5cGUYASABKAUSEQoJU2VjdGlvbklkGAIg\r\n            ASgFIiIKEFRlYW1BdXRvTWF0Y2hBY2sSDgoGUmVzdWx0GAEgASgFIhgKFlRl\r\n            YW1BdXRvTWF0Y2hDYW5jZWxSZXEiKAoWVGVhbUF1dG9NYXRjaENhbmNlbEFj\r\n            axIOCgZSZXN1bHQYASABKAUiKwoWVGVhbUF1dGhvcml0eUNoYW5nZVJlcRIR\r\n            CglBdXRob3JpdHkYASABKAUiOwoWVGVhbUF1dGhvcml0eUNoYW5nZUFjaxIO\r\n            CgZSZXN1bHQYASABKAUSEQoJQXV0aG9yaXR5GAIgASgFIlIKC1RlYW1Kb2lu\r\n            UmVxEhYKDlRlYW1JbnN0YW5jZUlkGAEgASgFEhgKEEdhbWVGdW5jdGlvblR5\r\n            cGUYAiABKAUSEQoJU2VjdGlvbklkGAMgASgFIlEKC1RlYW1Kb2luQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRIyCgRUZWFtGAIgASgLMiQuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb1RlYW0iTwoRVGVhbU1lbWJlckpvaW5OdGYSOgoG\r\n            TWVtYmVyGAEgASgLMiouQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlBy\r\n            b1RlYW1NZW1iZXIiDQoLVGVhbVF1aXRSZXEiHQoLVGVhbVF1aXRBY2sSDgoG\r\n            UmVzdWx0GAEgASgFIlIKEVRlYW1NZW1iZXJRdWl0TnRmEhIKClF1aXRVc2Vy\r\n            SWQYASABKAkSDgoGTGVhZGVyGAIgASgJEhkKEUxlYWRlcktpY2tPdXRUaW1l\r\n            GAMgASgDIhAKDlRlYW1JbmZvR2V0UmVxInMKDlRlYW1JbmZvR2V0QWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRIyCgRUZWFtGAIgASgLMiQuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb1RlYW0SHQoVRnJvbnRPZllvdVdhaXRpbmdOdW1z\r\n            GAMgASgFIicKDVRlYW1JbnZpdGVSZXESFgoOSW52aXRlZVVzZXJJZHMYASAD\r\n            KAkiHwoNVGVhbUludml0ZUFjaxIOCgZSZXN1bHQYASABKAUidQoXVGVhbUlu\r\n            dml0YXRpb25BY2NlcHRSZXESFgoOVGVhbUluc3RhbmNlSWQYASABKAUSFQoN\r\n            SW52aXRlclVzZXJJZBgCIAEoCRIYChBHYW1lRnVuY3Rpb25UeXBlGAMgASgF\r\n            EhEKCVNlY3Rpb25JZBgEIAEoBSJdChdUZWFtSW52aXRhdGlvbkFjY2VwdEFj\r\n            axIOCgZSZXN1bHQYASABKAUSMgoEVGVhbRgCIAEoCzIkLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9UZWFtIkkKGFRlYW1JbnZpdGF0aW9uUmVm\r\n            dXNlZFJlcRIWCg5UZWFtSW5zdGFuY2VJZBgBIAEoBRIVCg1JbnZpdGVyVXNl\r\n            cklkGAIgASgJIlkKGFRlYW1JbnZpdGF0aW9uUmVmdXNlZEFjaxIOCgZSZXN1\r\n            bHQYASABKAUSFgoOVGVhbUluc3RhbmNlSWQYAiABKAUSFQoNSW52aXRlclVz\r\n            ZXJJZBgDIAEoCSJsChtUZWFtTWVtYmVyUG9zaXRpb25DaGFuZ2VSZXESTQoN\r\n            UG9zaXRpb25JbmZvcxgBIAMoCzI2LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9UZWFtTWVtYmVyUG9zaXRpb25JbmZvIi0KG1RlYW1NZW1iZXJQ\r\n            b3NpdGlvbkNoYW5nZUFjaxIOCgZSZXN1bHQYASABKAUibAobVGVhbU1lbWJl\r\n            clBvc2l0aW9uQ2hhbmdlTnRmEk0KDVBvc2l0aW9uSW5mb3MYASADKAsyNi5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvVGVhbU1lbWJlclBvc2l0\r\n            aW9uSW5mbyJTCh1QbGF5ZXJBdXRvTWF0Y2hUZWFtU3VjY2Vzc050ZhIyCgRU\r\n            ZWFtGAEgASgLMiQuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1Rl\r\n            YW0iKwoWVGVhbUF1dGhvcml0eUNoYW5nZU50ZhIRCglBdXRob3JpdHkYASAB\r\n            KAUiUwoNVGVhbUludml0ZU50ZhJCCgpJbnZpdGVJbmZvGAEgASgLMi4uQmxh\r\n            Y2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1RlYW1JbnZpdGVJbmZvIkEK\r\n            GFRlYW1JbnZpdGF0aW9uUmVmdXNlZE50ZhIOCgZSZXN1bHQYASABKAUSFQoN\r\n            SW52aXRlZVVzZXJJZBgCIAEoCSIkChJUZWFtU2VsZktpY2tPdXROdGYSDgoG\r\n            UmVhc29uGAEgASgFIhQKElRlYW1CYXR0bGVTdGFydFJlcSIkChJUZWFtQmF0\r\n            dGxlU3RhcnRBY2sSDgoGUmVzdWx0GAEgASgFIi8KFVRlYW1DaGFuZ2VTdGF5\r\n            RmxhZ1JlcRIWCg5TdGF5QXRUZWFtRmxhZxgBIAEoCCI/ChVUZWFtQ2hhbmdl\r\n            U3RheUZsYWdBY2sSDgoGUmVzdWx0GAEgASgFEhYKDlN0YXlBdFRlYW1GbGFn\r\n            GAIgASgIIhEKD1RlYW1HZXRSZWFkeVJlcSIhCg9UZWFtR2V0UmVhZHlBY2sS\r\n            DgoGUmVzdWx0GAEgASgFIhQKElRlYW1DYW5jZWxSZWFkeVJlcSIkChJUZWFt\r\n            Q2FuY2VsUmVhZHlBY2sSDgoGUmVzdWx0GAEgASgFIkUKGFRlYW1NZW1iZXJS\r\n            ZWFkeVN0YXR1c050ZhIUCgxUYXJnZXRVc2VySWQYASABKAkSEwoLUmVhZHlT\r\n            dGF0dXMYAiABKAhiBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[41]
		{
			new GeneratedClrTypeInfo(typeof(TeamCreateReq), TeamCreateReq.Parser, new string[3] { "GameFunctionType", "SectionId", "Setting" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamCreateAck), TeamCreateAck.Parser, new string[2] { "Result", "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamViewReq), TeamViewReq.Parser, new string[3] { "GameFunctionType", "ChapterId", "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamViewAck), TeamViewAck.Parser, new string[2] { "Result", "Teams" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAutoMatchReq), TeamAutoMatchReq.Parser, new string[2] { "GameFunctionType", "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAutoMatchAck), TeamAutoMatchAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAutoMatchCancelReq), TeamAutoMatchCancelReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAutoMatchCancelAck), TeamAutoMatchCancelAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAuthorityChangeReq), TeamAuthorityChangeReq.Parser, new string[1] { "Authority" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAuthorityChangeAck), TeamAuthorityChangeAck.Parser, new string[2] { "Result", "Authority" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamJoinReq), TeamJoinReq.Parser, new string[3] { "TeamInstanceId", "GameFunctionType", "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamJoinAck), TeamJoinAck.Parser, new string[2] { "Result", "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberJoinNtf), TeamMemberJoinNtf.Parser, new string[1] { "Member" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamQuitReq), TeamQuitReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamQuitAck), TeamQuitAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberQuitNtf), TeamMemberQuitNtf.Parser, new string[3] { "QuitUserId", "Leader", "LeaderKickOutTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInfoGetReq), TeamInfoGetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInfoGetAck), TeamInfoGetAck.Parser, new string[3] { "Result", "Team", "FrontOfYouWaitingNums" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInviteReq), TeamInviteReq.Parser, new string[1] { "InviteeUserIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInviteAck), TeamInviteAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInvitationAcceptReq), TeamInvitationAcceptReq.Parser, new string[4] { "TeamInstanceId", "InviterUserId", "GameFunctionType", "SectionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInvitationAcceptAck), TeamInvitationAcceptAck.Parser, new string[2] { "Result", "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInvitationRefusedReq), TeamInvitationRefusedReq.Parser, new string[2] { "TeamInstanceId", "InviterUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInvitationRefusedAck), TeamInvitationRefusedAck.Parser, new string[3] { "Result", "TeamInstanceId", "InviterUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberPositionChangeReq), TeamMemberPositionChangeReq.Parser, new string[1] { "PositionInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberPositionChangeAck), TeamMemberPositionChangeAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberPositionChangeNtf), TeamMemberPositionChangeNtf.Parser, new string[1] { "PositionInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerAutoMatchTeamSuccessNtf), PlayerAutoMatchTeamSuccessNtf.Parser, new string[1] { "Team" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamAuthorityChangeNtf), TeamAuthorityChangeNtf.Parser, new string[1] { "Authority" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInviteNtf), TeamInviteNtf.Parser, new string[1] { "InviteInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamInvitationRefusedNtf), TeamInvitationRefusedNtf.Parser, new string[2] { "Result", "InviteeUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamSelfKickOutNtf), TeamSelfKickOutNtf.Parser, new string[1] { "Reason" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamBattleStartReq), TeamBattleStartReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamBattleStartAck), TeamBattleStartAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamChangeStayFlagReq), TeamChangeStayFlagReq.Parser, new string[1] { "StayAtTeamFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamChangeStayFlagAck), TeamChangeStayFlagAck.Parser, new string[2] { "Result", "StayAtTeamFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamGetReadyReq), TeamGetReadyReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamGetReadyAck), TeamGetReadyAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamCancelReadyReq), TeamCancelReadyReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamCancelReadyAck), TeamCancelReadyAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamMemberReadyStatusNtf), TeamMemberReadyStatusNtf.Parser, new string[2] { "TargetUserId", "ReadyStatus" }, null, null, null)
		}));
	}
}
