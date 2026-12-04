using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class UserBaseReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserBaseReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJkYi91c2VyX2Jhc2UucHJvdG8SCHByb3RvX2RiIowCCghVc2VyQmFzZRIP" + "CgdhY2NvdW50GAEgASgJEg8KB2NoYW5uZWwYAiABKAkSDgoGdXNlcklkGAMg" + "ASgNEhAKCHVzZXJOYW1lGAQgASgJEhAKCHNlcnZlcklkGAUgASgFEhIKCnNl" + "cnZlck5hbWUYBiABKAkSDQoFbGV2ZWwYByABKAUSEgoKY3JlYXRlVGltZRgI" + "IAEoAxIVCg1sYXN0TG9naW5UaW1lGAkgASgDEhYKDmxhc3RMb2dvdXRUaW1l" + "GAogASgDEhoKEmxhc3REYWlseVJlc2V0VGltZRgLIAEoAxIoCghiYXNlRGF0" + "YRgMIAEoCzIWLnByb3RvX2RiLlVzZXJCYXNlRGF0YSLEAQoMVXNlckJhc2VE" + "YXRhEiAKBGhlYWQYASABKAsyEi5wcm90b19kYi5Vc2VySGVhZBItCghzdGF0" + "RGF0YRgCIAEoCzIbLnByb3RvX2RiLlVzZXJTdGF0aXN0aWNEYXRhEhEKCXNp" + "Z25hdHVyZRgDIAEoCRINCgVndWVzdBgEIAEoCBIPCgdiYW5UaW1lGA0gASgD" + "EjAKDHNraW5TaG93RGF0YRgOIAMoCzIaLnByb3RvX2RiLlVzZXJTa2luU2hv" + "d0RhdGEieAoIVXNlckhlYWQSOAoLZGVjb3JhdGlvbnMYASADKAsyIy5wcm90" + "b19kYi5Vc2VySGVhZC5EZWNvcmF0aW9uc0VudHJ5GjIKEERlY29yYXRpb25z" + "RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASLVBAoRVXNl" + "clN0YXRpc3RpY0RhdGESHAoUdG9kYXlUb3RhbE9ubGluZVRpbWUYASABKAMS" + "GwoTY3VtdWxhdGl2ZUxvZ2luRGF5cxgCIAEoBRIdChVTaG93QWNoaWV2ZW1l" + "bnRNZWRhbHMYAyADKAUSGwoTdXNlclRvdGFsT25saW5lVGltZRgEIAEoAxIL" + "CgNleHAYBSABKAMSEQoJU2hvd1JvbGVzGAYgAygFEh4KFmJhdHRsZVNldHRs" + "ZUxpa2VkQ291bnQYByABKAUSHQoVZ2Fpbl9sZXZlbF9yZXdhcmRfaWRzGAgg" + "AygFEh4KFlByb2hpYml0ZWRWaWV3QnlPdGhlcnMYCSABKAgSGAoQc2hvd191" + "c2VyX3BhcmFtcxgKIAMoBRITCgtwdnBfY3VyX2RhbhgLIAEoBRITCgtwdnBf" + "bWF4X2RhbhgMIAEoBRIRCgltdnBfY291bnQYDSABKAUSFAoMYmF0dGxlX2Nv" + "dW50GA4gASgFEhIKCnJvbGVfY291bnQYDyABKAUSFwoPcm9sZV9za2luX2Nv" + "dW50GBAgASgFEh4KFnJvbGVfd2VhcG9uX3NraW5fY291bnQYESABKAUSGgoS" + "Y3VtdWxhdGl2ZVJlY2hhcmdlGBIgASgDEicKH3BlcnNvbmFsaXR5X3Nob3dp" + "bmdfbGlrZWRfY291bnQYEyABKAMSGQoRdG90YWxfZ3JhZGVfc2NvcmUYFCAB" + "KAMSFAoMd2lubmVyX2NvdW50GBUgASgFEhoKEmxhc3RfcmVjaGFyZ2VfdGlt" + "ZRgWIAEoAyKOAQoQVXNlclNraW5TaG93RGF0YRIUCgxyb2xlX3NraW5faWQY" + "ASABKAUSGQoRbG9hZGluZ19ib3JkZXJfaWQYAiABKAUSEQoJaXNfYnJva2Vu" + "GAMgASgIEhYKDndlYXBvbl9za2luX2lkGAQgASgFEh4KFndlYXBvbl92YXJp" + "YW50X3NraW5faWQYBSABKAVCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3Rv" + "Mw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserBase), UserBase.Parser, new string[12]
			{
				"Account", "Channel", "UserId", "UserName", "ServerId", "ServerName", "Level", "CreateTime", "LastLoginTime", "LastLogoutTime",
				"LastDailyResetTime", "BaseData"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserBaseData), UserBaseData.Parser, new string[6] { "Head", "StatData", "Signature", "Guest", "BanTime", "SkinShowData" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserHead), UserHead.Parser, new string[1] { "Decorations" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(UserStatisticData), UserStatisticData.Parser, new string[22]
			{
				"TodayTotalOnlineTime", "CumulativeLoginDays", "ShowAchievementMedals", "UserTotalOnlineTime", "Exp", "ShowRoles", "BattleSettleLikedCount", "GainLevelRewardIds", "ProhibitedViewByOthers", "ShowUserParams",
				"PvpCurDan", "PvpMaxDan", "MvpCount", "BattleCount", "RoleCount", "RoleSkinCount", "RoleWeaponSkinCount", "CumulativeRecharge", "PersonalityShowingLikedCount", "TotalGradeScore",
				"WinnerCount", "LastRechargeTime"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSkinShowData), UserSkinShowData.Parser, new string[5] { "RoleSkinId", "LoadingBorderId", "IsBroken", "WeaponSkinId", "WeaponVariantSkinId" }, null, null, null)
		}));
	}
}
