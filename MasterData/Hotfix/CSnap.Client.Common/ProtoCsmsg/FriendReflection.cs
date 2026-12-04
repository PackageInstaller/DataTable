using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class FriendReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FriendReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRtZXNzYWdlL2ZyaWVuZC5wcm90bxILcHJvdG9fY3Ntc2caE29iamVjdC9m" + "cmllbmQucHJvdG8aEW9iamVjdC91c2VyLnByb3RvIiYKDkNTX0FwcGx5RnJp" + "ZW5kEhQKDHRhcmdldFVzZXJJZBgBIAEoDSI5Cg5TQ19BcHBseUZyaWVuZBIU" + "Cgx0YXJnZXRVc2VySWQYASABKA0SEQoJZXJyb3JDb2RlGAIgASgFIj8KGENT" + "X0RlYWxGcmllbmRBcHBsaWNhdGlvbhIUCgx0YXJnZXRVc2VySWQYASABKA0S" + "DQoFYWdyZWUYAiABKAgiQwoYU0NfRGVhbEZyaWVuZEFwcGxpY2F0aW9uEhQK" + "DHRhcmdldFVzZXJJZBgBIAEoDRIRCgllcnJvckNvZGUYAiABKAUiLAobQ1Nf" + "RGVhbEFsbEZyaWVuZEFwcGxpY2F0aW9uEg0KBWFncmVlGAEgASgIIiQKDENT" + "X0RlbEZyaWVuZBIUCgx0YXJnZXRVc2VySWQYASABKA0iNwoMU0NfRGVsRnJp" + "ZW5kEhQKDHRhcmdldFVzZXJJZBgBIAEoDRIRCgllcnJvckNvZGUYAiABKAUi" + "JgoOQ1NfQmxhY2tGcmllbmQSFAoMdGFyZ2V0VXNlcklkGAEgASgNIjkKDlND" + "X0JsYWNrRnJpZW5kEhQKDHRhcmdldFVzZXJJZBgBIAEoDRIRCgllcnJvckNv" + "ZGUYAiABKAUiLAoUQ1NfRGVsZXRlQmxhY2tGcmllbmQSFAoMdGFyZ2V0VXNl" + "cklkGAEgASgNIj8KFFNDX0RlbGV0ZUJsYWNrRnJpZW5kEhQKDHRhcmdldFVz" + "ZXJJZBgBIAEoDRIRCgllcnJvckNvZGUYAiABKAUiZQoXU0NfVXBkYXRlRnJp" + "ZW5kQmFzZUluZm8SEgoKdXBkYXRlVHlwZRgBIAEoBRI2ChBmcmllbmRfYmFz" + "ZV9pbmZvGAIgASgLMhwucHJvdG9fb2JqZWN0LkZyaWVuZEJhc2VJbmZvIngK" + "DVNDX0ZyaWVuZEluZm8SMAoKZnJpZW5kTGlzdBgBIAMoCzIcLnByb3RvX29i" + "amVjdC5GcmllbmRCYXNlSW5mbxI1Cg9ibGFja0ZyaWVuZExpc3QYAiADKAsy" + "HC5wcm90b19vYmplY3QuRnJpZW5kQmFzZUluZm8iSwoWU0NfUGVuZGluZ0Fw" + "cGxpY2F0aW9ucxIxCgthcHBseV9pbmZvcxgBIAMoCzIcLnByb3RvX29iamVj" + "dC5GcmllbmRCYXNlSW5mbyIoChRTQ19GcmllbmRWaWV3TGlzdE5ldxIQCgh2" + "aWV3VHlwZRgBIAMoBSIVChNDU19SZWNvbW1lbmRGcmllbmRzIicKD0NTX1Nl" + "YXJjaEZyaWVuZBIUCgx0YXJnZXRVc2VySWQYASABKA0ibgoPU0NfU2VhcmNo" + "RnJpZW5kEhQKDHRhcmdldFVzZXJJZBgBIAEoDRIyCgxzZWFyY2hGcmllbmQY" + "AiABKAsyHC5wcm90b19vYmplY3QuRnJpZW5kQmFzZUluZm8SEQoJZXJyb3JD" + "b2RlGAMgASgFIk0KFUNTX0ludml0ZUZyaWVuZFRvVGVhbRIUCgx0YXJnZXRV" + "c2VySWQYASABKA0SDgoGdGVhbUlkGAIgASgEEg4KBm1vZGVJZBgDIAEoBSJQ" + "ChVTQ19JbnZpdGVGcmllbmRUb1RlYW0SFAoMdGFyZ2V0VXNlcklkGAEgASgN" + "Eg4KBnRlYW1JZBgCIAEoBBIRCgllcnJvckNvZGUYAyABKAUimwEKGFNDX1Jl" + "Y2VpdmVUZWFtSW52aXRhdGlvbhISCgpmcm9tVXNlcklkGAEgASgNEikKCXVz" + "ZXJfaGVhZBgCIAEoCzIWLnByb3RvX29iamVjdC5Vc2VySGVhZBIMCgRuYW1l" + "GAMgASgJEg4KBnRlYW1JZBgEIAEoBBIOCgZtb2RlSWQYBSABKAUSEgoKY29t" + "YmF0VHlwZRgGIAEoBSJfChxDU19EZWFsUmVjZWl2ZVRlYW1JbnZpdGF0aW9u" + "EhIKCmZyb21Vc2VySWQYASABKA0SDgoGdGVhbUlkGAIgASgEEg0KBWFncmVl" + "GAMgASgIEgwKBHRpbWUYBCABKAMiVQocU0NfRGVhbFJlY2VpdmVUZWFtSW52" + "aXRhdGlvbhISCgpmcm9tVXNlcklkGAEgASgNEg4KBnRlYW1JZBgCIAEoBBIR" + "CgllcnJvckNvZGUYAyABKAUiIQoNQ1NfVmlld0ZyaWVuZBIQCgh2aWV3VHlw" + "ZRgBIAEoBSJOCg1TQ19WaWV3RnJpZW5kEhAKCHZpZXdUeXBlGAEgASgFEisK" + "BWluZm9zGAIgAygLMhwucHJvdG9fb2JqZWN0LkZyaWVuZEJhc2VJbmZvIpAB" + "ChpTQ19VcGRhdGVGcmllbmRPbmxpbmVTdGF0ZRIOCgZ1c2VySWQYASABKA0S" + "DQoFc3RhdGUYAiABKAUSEgoKc3RhcnRfdGltZRgDIAEoAxIUCgxtZW1iZXJf" + "Y291bnQYBCABKAUSGAoQbWF4X21lbWJlcl9jb3VudBgFIAEoBRIPCgdtb2Rl" + "X2lkGAYgASgFIlIKD0NTX0ludml0ZUZyaWVuZBIWCg50YXJnZXRfdXNlcl9p" + "ZBgBIAEoDRITCgtpbnZpdGVfdHlwZRgCIAEoBRISCgphcHBseV9qb2luGAMg" + "ASgIImUKD1NDX0ludml0ZUZyaWVuZBIWCg50YXJnZXRfdXNlcl9pZBgBIAEo" + "DRITCgtpbnZpdGVfdHlwZRgCIAEoBRIRCgllcnJvckNvZGUYAyABKAUSEgoK" + "YXBwbHlfam9pbhgEIAEoCCLXAQoUU0NfUmVjZWl2ZUludml0YXRpb24SFAoM" + "ZnJvbV91c2VyX2lkGAEgASgNEikKCXVzZXJfaGVhZBgCIAEoCzIWLnByb3Rv" + "X29iamVjdC5Vc2VySGVhZBIMCgRuYW1lGAMgASgJEg8KB21vZGVfaWQYBCAB" + "KAUSEwoLY29tYmF0X3R5cGUYBSABKAUSEwoLaW52aXRlX3R5cGUYBiABKAUS" + "EQoJaW52aXRlX3RvGAcgASgEEhIKCmFwcGx5X2pvaW4YCCABKAgSDgoGZGFu" + "X2lkGAkgASgFInsKGENTX0RlYWxSZWNlaXZlSW52aXRhdGlvbhIUCgxmcm9t" + "X3VzZXJfaWQYASABKA0SDQoFYWdyZWUYAiABKAgSEwoLaW52aXRlX3R5cGUY" + "AyABKAUSEQoJaW52aXRlX3RvGAQgASgEEhIKCmFwcGx5X2pvaW4YBSABKAgi" + "fwoYU0NfRGVhbFJlY2VpdmVJbnZpdGF0aW9uEhQKDGZyb21fdXNlcl9pZBgB" + "IAEoDRITCgtpbnZpdGVfdHlwZRgCIAEoBRIRCglpbnZpdGVfdG8YAyABKAQS" + "EQoJZXJyb3JDb2RlGAQgASgFEhIKCmFwcGx5X2pvaW4YBSABKAgiLQoUQ1Nf" + "RnV6enlTZWFyY2hGcmllbmQSFQoNc2VhcmNoX3ByZWZpeBgBIAEoCSJ1ChRT" + "Q19GdXp6eVNlYXJjaEZyaWVuZBIVCg1zZWFyY2hfcHJlZml4GAEgASgJEjMK" + "DXNlYXJjaF9mcmllbmQYAiADKAsyHC5wcm90b19vYmplY3QuRnJpZW5kQmFz" + "ZUluZm8SEQoJZXJyb3JDb2RlGAMgASgFQhZaFHB4L3Byb3RvL3Byb3RvX2Nz" + "bXNnYgZwcm90bzM="), new FileDescriptor[2]
		{
			ProtoObject.FriendReflection.Descriptor,
			ProtoObject.UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[33]
		{
			new GeneratedClrTypeInfo(typeof(CS_ApplyFriend), CS_ApplyFriend.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ApplyFriend), SC_ApplyFriend.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DealFriendApplication), CS_DealFriendApplication.Parser, new string[2] { "TargetUserId", "Agree" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DealFriendApplication), SC_DealFriendApplication.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DealAllFriendApplication), CS_DealAllFriendApplication.Parser, new string[1] { "Agree" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DelFriend), CS_DelFriend.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DelFriend), SC_DelFriend.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_BlackFriend), CS_BlackFriend.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BlackFriend), SC_BlackFriend.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DeleteBlackFriend), CS_DeleteBlackFriend.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DeleteBlackFriend), SC_DeleteBlackFriend.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateFriendBaseInfo), SC_UpdateFriendBaseInfo.Parser, new string[2] { "UpdateType", "FriendBaseInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_FriendInfo), SC_FriendInfo.Parser, new string[2] { "FriendList", "BlackFriendList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PendingApplications), SC_PendingApplications.Parser, new string[1] { "ApplyInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_FriendViewListNew), SC_FriendViewListNew.Parser, new string[1] { "ViewType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RecommendFriends), CS_RecommendFriends.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SearchFriend), CS_SearchFriend.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SearchFriend), SC_SearchFriend.Parser, new string[3] { "TargetUserId", "SearchFriend", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_InviteFriendToTeam), CS_InviteFriendToTeam.Parser, new string[3] { "TargetUserId", "TeamId", "ModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_InviteFriendToTeam), SC_InviteFriendToTeam.Parser, new string[3] { "TargetUserId", "TeamId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReceiveTeamInvitation), SC_ReceiveTeamInvitation.Parser, new string[6] { "FromUserId", "UserHead", "Name", "TeamId", "ModeId", "CombatType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DealReceiveTeamInvitation), CS_DealReceiveTeamInvitation.Parser, new string[4] { "FromUserId", "TeamId", "Agree", "Time" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DealReceiveTeamInvitation), SC_DealReceiveTeamInvitation.Parser, new string[3] { "FromUserId", "TeamId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ViewFriend), CS_ViewFriend.Parser, new string[1] { "ViewType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ViewFriend), SC_ViewFriend.Parser, new string[2] { "ViewType", "Infos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateFriendOnlineState), SC_UpdateFriendOnlineState.Parser, new string[6] { "UserId", "State", "StartTime", "MemberCount", "MaxMemberCount", "ModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_InviteFriend), CS_InviteFriend.Parser, new string[3] { "TargetUserId", "InviteType", "ApplyJoin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_InviteFriend), SC_InviteFriend.Parser, new string[4] { "TargetUserId", "InviteType", "ErrorCode", "ApplyJoin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReceiveInvitation), SC_ReceiveInvitation.Parser, new string[9] { "FromUserId", "UserHead", "Name", "ModeId", "CombatType", "InviteType", "InviteTo", "ApplyJoin", "DanId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DealReceiveInvitation), CS_DealReceiveInvitation.Parser, new string[5] { "FromUserId", "Agree", "InviteType", "InviteTo", "ApplyJoin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DealReceiveInvitation), SC_DealReceiveInvitation.Parser, new string[5] { "FromUserId", "InviteType", "InviteTo", "ErrorCode", "ApplyJoin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_FuzzySearchFriend), CS_FuzzySearchFriend.Parser, new string[1] { "SearchPrefix" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_FuzzySearchFriend), SC_FuzzySearchFriend.Parser, new string[3] { "SearchPrefix", "SearchFriend", "ErrorCode" }, null, null, null)
		}));
	}
}
