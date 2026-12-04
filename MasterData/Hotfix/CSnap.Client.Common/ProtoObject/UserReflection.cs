using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class UserReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvdXNlci5wcm90bxIMcHJvdG9fb2JqZWN0GhJvYmplY3QvdHJv" + "b3AucHJvdG8izwIKCFVzZXJCYXNlEiQKBGhlYWQYASABKAsyFi5wcm90b19v" + "YmplY3QuVXNlckhlYWQSEAoIc2VydmVySWQYAiABKAUSDgoGdXNlcklkGAMg" + "ASgNEhAKCHVzZXJOYW1lGAQgASgJEhEKCXNpZ25hdHVyZRgFIAEoCRISCgpz" + "ZXJ2ZXJOYW1lGAYgASgJEjYKDXN0YXRpc3RpY0RhdGEYByABKAsyHy5wcm90" + "b19vYmplY3QuVXNlclN0YXRpc3RpY0RhdGESDwoHYWNjb3VudBgIIAEoCRIN" + "CgVsZXZlbBgJIAEoBRITCgtsYXN0TG9naW5UcxgKIAEoAxIQCghpc09ubGlu" + "ZRgLIAEoCBINCgVndWVzdBgMIAEoCBI0Cgxza2luU2hvd0RhdGEYDiADKAsy" + "Hi5wcm90b19vYmplY3QuVXNlclNraW5TaG93RGF0YSKbAQoIVXNlckhlYWQS" + "DgoGaGVhZElkGAEgASgFEg8KB2ZyYW1lSWQYAiABKAUSFAoMY2hhdEJ1YmJs" + "ZUlkGAMgASgFEhUKDXByb2ZpbGVDYXJkSWQYBCABKAUSEwoLaG9ub3JpZmlj" + "SWQYBSABKAUSFwoPbG9hZGluZ0JvcmRlcklkGAYgASgFEhMKC25hbWVwbGF0" + "ZUlkGAcgASgFIpwEChFVc2VyU3RhdGlzdGljRGF0YRIcChR0b2RheVRvdGFs" + "T25saW5lVGltZRgBIAEoAxIbChNjdW11bGF0aXZlTG9naW5EYXlzGAIgASgF" + "Eh4KFnNob3dBY2hpZXZlbWVudE1lZGFsSWQYAyADKAUSCwoDZXhwGAQgASgD" + "EhEKCXNob3dSb2xlcxgFIAMoBRIYChBzaG93X3VzZXJfcGFyYW1zGAYgAygF" + "EiEKGXByb2hpYml0ZWRfdmlld19ieV9vdGhlcnMYByABKAgSEwoLcHZwX2N1" + "cl9kYW4YCCABKAUSEwoLcHZwX21heF9kYW4YCSABKAUSEQoJbXZwX2NvdW50" + "GAogASgFEhQKDGJhdHRsZV9jb3VudBgLIAEoBRISCgpyb2xlX2NvdW50GAwg" + "ASgFEhcKD3JvbGVfc2tpbl9jb3VudBgNIAEoBRIeChZyb2xlX3dlYXBvbl9z" + "a2luX2NvdW50GA4gASgFEh4KFnVzZXJfdG90YWxfb25saW5lX3RpbWUYDyAB" + "KAMSGgoSY3VtdWxhdGl2ZVJlY2hhcmdlGBAgASgDEicKH3BlcnNvbmFsaXR5" + "X3Nob3dpbmdfbGlrZWRfY291bnQYEyABKAMSGQoRdG90YWxfZ3JhZGVfc2Nv" + "cmUYFCABKAMSFAoMd2lubmVyX2NvdW50GBUgASgFEhkKEXRlbXBfYmF0dGxl" + "X2NvdW50GBYgASgFIqUBChJVc2VyQmFzZVNpbXBsZVNob3cSDgoGdXNlcklk" + "GAEgASgNEiQKBGhlYWQYAiABKAsyFi5wcm90b19vYmplY3QuVXNlckhlYWQS" + "EAoIdXNlck5hbWUYAyABKAkSDQoFbGV2ZWwYBCABKAUSGAoQc2hvd191c2Vy" + "X3BhcmFtcxgGIAMoBRIRCglzaWduYXR1cmUYByABKAkSCwoDZGFuGAggASgF" + "IpQBChRVc2VyQmF0dGxlU2ltcGxlU2hvdxIzCgl1c2VyX2Jhc2UYASABKAsy" + "IC5wcm90b19vYmplY3QuVXNlckJhc2VTaW1wbGVTaG93EjYKBXRyb29wGAIg" + "ASgLMicucHJvdG9fb2JqZWN0LlVzZXJUcm9vcFJvbGVCYXNlU2hvd0luZm8S" + "DwoHY2FtcF9pZBgDIAEoBSJ/CgxVcmdlbnROb3RpY2USCgoCaWQYASABKAUS" + "DQoFdGl0bGUYAiABKAkSDwoHY29udGVudBgDIAEoCRIPCgdlbmRUaW1lGAQg" + "ASgDEg0KBW9yZGVyGAUgASgFEhEKCXN0YXJ0VGltZRgGIAEoAxIQCghsYW5n" + "dWFnZRgHIAEoCSKOAQoQVXNlclNraW5TaG93RGF0YRIUCgxyb2xlX3NraW5f" + "aWQYASABKAUSGQoRbG9hZGluZ19ib3JkZXJfaWQYAiABKAUSEQoJaXNfYnJv" + "a2VuGAMgASgIEhYKDndlYXBvbl9za2luX2lkGAQgASgFEh4KFndlYXBvbl92" + "YXJpYW50X3NraW5faWQYBSABKAUqUwoUQmlydGhDb250aW5lbnRTdGF0dXMS" + "DAoIQkNTX05vbmUQABIOCgpCQ1NfTm9ybWFsEAESDwoLQkNTX0Nyb3dkZWQQ" + "AhIMCghCQ1NfRnVsbBADQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJv" + "dG8z"), new FileDescriptor[1] { TroopReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[1] { typeof(BirthContinentStatus) }, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(UserBase), UserBase.Parser, new string[13]
			{
				"Head", "ServerId", "UserId", "UserName", "Signature", "ServerName", "StatisticData", "Account", "Level", "LastLoginTs",
				"IsOnline", "Guest", "SkinShowData"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserHead), UserHead.Parser, new string[7] { "HeadId", "FrameId", "ChatBubbleId", "ProfileCardId", "HonorificId", "LoadingBorderId", "NameplateId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserStatisticData), UserStatisticData.Parser, new string[20]
			{
				"TodayTotalOnlineTime", "CumulativeLoginDays", "ShowAchievementMedalId", "Exp", "ShowRoles", "ShowUserParams", "ProhibitedViewByOthers", "PvpCurDan", "PvpMaxDan", "MvpCount",
				"BattleCount", "RoleCount", "RoleSkinCount", "RoleWeaponSkinCount", "UserTotalOnlineTime", "CumulativeRecharge", "PersonalityShowingLikedCount", "TotalGradeScore", "WinnerCount", "TempBattleCount"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserBaseSimpleShow), UserBaseSimpleShow.Parser, new string[7] { "UserId", "Head", "UserName", "Level", "ShowUserParams", "Signature", "Dan" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserBattleSimpleShow), UserBattleSimpleShow.Parser, new string[3] { "UserBase", "Troop", "CampId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UrgentNotice), UrgentNotice.Parser, new string[7] { "Id", "Title", "Content", "EndTime", "Order", "StartTime", "Language" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSkinShowData), UserSkinShowData.Parser, new string[5] { "RoleSkinId", "LoadingBorderId", "IsBroken", "WeaponSkinId", "WeaponVariantSkinId" }, null, null, null)
		}));
	}
}
