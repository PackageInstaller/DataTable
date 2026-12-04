using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class UserReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi91c2VyLnByb3RvEghwcm90b19kYhoaZGIvYWNjdW11bGF0aW9uX2Rh" + "dGEucHJvdG8aFGRiL2FjaGlldmVtZW50LnByb3RvGhFkYi9hY3Rpdml0eS5w" + "cm90bxoUZGIvYWN0aXZpdHlfYnAucHJvdG8aH2RiL2FjdGl2aXR5X29ubGlu" + "ZV9yZXdhcmQucHJvdG8aGGRiL3JlY2hhcmdlX3JlYmF0ZS5wcm90bxodZGIv" + "YWN0aXZpdHlfZ3Jvd3RoX2Z1bmQucHJvdG8aGGRiL3dlZWtfbW9udGhfY2Fy" + "ZC5wcm90bxocZGIvaXRlbV9vdXRwdXRfbW9uaXRlci5wcm90bxoWZGIvYWN0" + "aXZpdHlfcmFuay5wcm90bxoWZGIvYWN0aXZpdHlfc2lnbi5wcm90bxoWZGIv" + "YWN0aXZpdHlfdGFzay5wcm90bxoaZGIvYXZhdGFyX2RlY29yYXRpb24ucHJv" + "dG8aD2RiL2JhdHRsZS5wcm90bxocZGIvYmF0dGxlX2luZmluaXRlX3BvaS5w" + "cm90bxoWZGIvYmF0dGxlX3NlYXNvbi5wcm90bxoaZGIvYmF0dGxlX3NldHRs" + "ZW1lbnQucHJvdG8aFWRiL2JhdHRsZV90b3dlci5wcm90bxoNZGIvY2hhdC5w" + "cm90bxoTZGIvZGVjb3JhdGlvbi5wcm90bxoNZGIvZHJvcC5wcm90bxoPZGIv" + "ZnJpZW5kLnByb3RvGhFkYi9mdW5jdGlvbi5wcm90bxoNZGIvaXRlbS5wcm90" + "bxoWZGIvbG90dGVyeV90YWJsZS5wcm90bxoNZGIvbWFpbC5wcm90bxoYZGIv" + "bWVkaWFfc3Vic2NyaWJlLnByb3RvGhBkYi9taXNzaW9uLnByb3RvGg5kYi9w" + "YXJhbS5wcm90bxoNZGIvcm9sZS5wcm90bxoQZGIvc2V0dGluZy5wcm90bxoN" + "ZGIvc2hvcC5wcm90bxoNZGIvc2lnbi5wcm90bxoNZGIvc2tpbi5wcm90bxoX" + "ZGIvdHJlYXN1cmVfY2hlc3QucHJvdG8aDmRiL3Ryb29wLnByb3RvGhJkYi9n" + "YWNoYV9ib3gucHJvdG8aEmRiL3VzZXJfYmFzZS5wcm90bxoXZGIvcG9wX3Vw" + "X3BhY2thZ2UucHJvdG8aDWRiL2J1ZmYucHJvdG8aIGRiL2FjdGl2aXR5X3Nv" + "Y2lhbF9maXNzaW9uLnByb3RvGilkYi9hY3Rpdml0eV9vcGVuX3NlcnZlcl9j" + "ZWxlYnJhdGlvbi5wcm90bxoSZGIvYmRfdW5sb2NrLnByb3RvGiNkYi9hY3Rp" + "dml0eV9iYXR0bGVfbGltaXRfZHJvcC5wcm90bxoYZGIvYmF0dGxlX3N1cnZp" + "dmFsLnByb3RvGhNkYi9yZXB1dGF0aW9uLnByb3RvIrATCghVc2VyRGF0YRIg" + "CgRiYXNlGAEgASgLMhIucHJvdG9fZGIuVXNlckJhc2USIAoEaXRlbRgCIAEo" + "CzISLnByb3RvX2RiLlVzZXJJdGVtEicKCnVzZXJfcGFyYW0YAyABKAsyEy5w" + "cm90b19kYi5Vc2VyUGFyYW0SJQoJdXNlcl9tYWlsGAQgASgLMhIucHJvdG9f" + "ZGIuVXNlck1haWwSLAoKZGVjb3JhdGlvbhgFIAEoCzIYLnByb3RvX2RiLlVz" + "ZXJEZWNvcmF0aW9uEiUKCXVzZXJfcm9sZRgGIAEoCzISLnByb3RvX2RiLlVz" + "ZXJSb2xlEikKC3VzZXJfdHJvb3BzGAcgASgLMhQucHJvdG9fZGIuVXNlclRy" + "b29wcxIrCgx1c2VyX3NldHRpbmcYCCABKAsyFS5wcm90b19kYi5Vc2VyU2V0" + "dGluZxInCgp1c2VyX3Nob3BzGAkgASgLMhMucHJvdG9fZGIuVXNlclNob3Bz" + "EjQKE3VzZXJfdHJlYXN1cmVfY2hlc3QYCiABKAsyFy5wcm90b19kYi5UcmVh" + "c3VyZUNoZXN0EisKDHVzZXJfbWlzc2lvbhgMIAEoCzIVLnByb3RvX2RiLlVz" + "ZXJNaXNzaW9uEiUKCXVzZXJfc2tpbhgNIAEoCzISLnByb3RvX2RiLlVzZXJT" + "a2luEikKC3VzZXJfZnJpZW5kGA4gASgLMhQucHJvdG9fZGIuVXNlckZyaWVu" + "ZBIyChBzaWduX3Jld2FyZF9saXN0GA8gASgLMhgucHJvdG9fZGIuU2lnblJl" + "d2FyZExpc3QSKAoKdXNlcl90b3dlchgQIAEoCzIULnByb3RvX2RiLlVzZXJU" + "b3dlcnMSOAoVdXNlcl9hY2hpZXZlbWVudF9saXN0GBEgASgLMhkucHJvdG9f" + "ZGIuQWNoaWV2ZW1lbnRMaXN0EiUKCXVzZXJfZHJvcBgSIAEoCzISLnByb3Rv" + "X2RiLlVzZXJEcm9wEj4KFnVzZXJfYWNjdW11bGF0aW9uX2RhdGEYEyABKAsy" + "Hi5wcm90b19kYi5Vc2VyQWNjdW11bGF0aW9uRGF0YRI2ChJ1c2VyX2FjdGl2" + "aXR5X2Jhc2UYFCABKAsyGi5wcm90b19kYi5Vc2VyQWN0aXZpdHlCYXNlEjYK" + "EnVzZXJfYWN0aXZpdHlfdGFzaxgVIAEoCzIaLnByb3RvX2RiLlVzZXJBY3Rp" + "dml0eVRhc2sSLgoNdXNlckZ1bmN0aW9ucxgWIAEoCzIXLnByb3RvX2RiLlVz" + "ZXJGdW5jdGlvbnMSOAoTdXNlcl9hY3Rpdml0eV9yYW5rcxgXIAEoCzIbLnBy" + "b3RvX2RiLlVzZXJBY3Rpdml0eVJhbmtzEkcKG3VzZXJfYWN0aXZpdHlfb25s" + "aW5lX3Jld2FyZBgYIAEoCzIiLnByb3RvX2RiLlVzZXJBY3Rpdml0eU9ubGlu" + "ZVJld2FyZBIyChN1c2VyX2xvdHRlcnlfdGFibGVzGBkgASgLMhUuVXNlckxv" + "dHRlcnlUYWJsZUluZm8SNAoQdXNlcl9hY3Rpdml0eV9icBgaIAEoCzIaLnBy" + "b3RvX2RiLlVzZXJCcEFjdGl2aXRpZXMSPQoWdXNlcl9pbmZpbml0ZV9wb2lf" + "aW5mbxgbIAEoCzIdLnByb3RvX2RiLlVzZXJJbmZpbml0ZVBvaUluZm8SOAoS" + "dXNlcl9hY3Rpdml0eV9zaWduGBwgASgLMhwucHJvdG9fZGIuVXNlclNpZ25B" + "Y3Rpdml0aWVzEiUKCXVzZXJfY2hhdBgdIAEoCzISLnByb3RvX2RiLlVzZXJD" + "aGF0Ej4KFnVzZXJfYXZhdGFyX2RlY29yYXRpb24YHiABKAsyHi5wcm90b19k" + "Yi5Vc2VyQXZhdGFyRGVjb3JhdGlvbhJGCht1c2VyX2FsbF9iYXR0bGVfc2Vh" + "c29uX2luZm8YHyABKAsyIS5wcm90b19kYi5Vc2VyQWxsQmF0dGxlU2Vhc29u" + "SW5mbxJBChh1c2VyX21lZGlhX3N1YnNjcmliZV9tYXAYICABKAsyHy5wcm90" + "b19kYi5Vc2VyTWVkaWFTdWJzY3JpYmVNYXASMwoQdXNlcl9zZXR0bGVtZW50" + "cxghIAEoCzIZLnByb3RvX2RiLlVzZXJTZXR0bGVtZW50cxInCgp1c2VyX21h" + "dGNoGCIgASgLMhMucHJvdG9fZGIuVXNlck1hdGNoEj4KFHVzZXJfcmVjaGFy" + "Z2VfcmViYXRlGCMgASgLMiAucHJvdG9fZGIuVXNlclJlY2hhcmdlUmViYXRl" + "SW5mbxI9ChR1c2VyX3dlZWtfbW9udGhfY2FyZBgkIAEoCzIfLnByb3RvX2Ri" + "LlVzZXJXZWVrTW9udGhDYXJkSW5mbxIuCg51c2VyX2dhY2hhX2JveBglIAEo" + "CzIWLnByb3RvX2RiLlVzZXJHYWNoYUJveBJHChl1c2VyX2FjdGl2aXR5X2dy" + "b3d0aF9mdW5kGCYgASgLMiQucHJvdG9fZGIuVXNlckFjdGl2aXR5R3Jvd3Ro" + "RnVuZEluZm8SOwoVdXNlcl9pdGVtX291dHB1dF9pbmZvGCcgASgLMhwucHJv" + "dG9fZGIuVXNlckl0ZW1PdXRwdXRJbmZvEjcKE3VzZXJfcG9wX3VwX3BhY2th" + "Z2UYKCABKAsyGi5wcm90b19kYi5Vc2VyUG9wVXBQYWNrYWdlEkkKGHVzZXJf" + "c29jaWFsX2Zpc3Npb25faW5mbxgqIAEoCzInLnByb3RvX2RiLlVzZXJBY3Rp" + "dml0eVNvY2lhbEZpc3Npb25JbmZvElEKHHVzZXJfb3Blbl9zZXJ2ZXJfY2Vs" + "ZWJyYXRpb24YKyABKAsyKy5wcm90b19kYi5Vc2VyQWN0aXZpdHlPcGVuU2Vy" + "dmVyQ2VsZWJyYXRpb24SJwoKdXNlcl9idWZmcxgsIAEoCzITLnByb3RvX2Ri" + "LlVzZXJCdWZmcxI3ChN1c2VyX2JkX3VubG9ja19pbmZvGC0gASgLMhoucHJv" + "dG9fZGIuVXNlckJkVW5sb2NrSW5mbxJXCh91c2VyX2FjdGl2aXR5X2JhdHRs" + "ZV9saW1pdF9kcm9wGC4gASgLMi4ucHJvdG9fZGIuVXNlckFjdGl2aXR5QmF0" + "dGxlTGltaXRFeHRyYURyb3BJbmZvEjYKEnVzZXJfc3Vydml2YWxfaW5mbxgv" + "IAEoCzIaLnByb3RvX2RiLlVzZXJTdXJ2aXZhbEluZm8SMQoPdXNlcl9yZXB1" + "dGF0aW9uGDAgASgLMhgucHJvdG9fZGIuVXNlclJlcHV0YXRpb25CE1oRcHgv" + "cHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[46]
		{
			AccumulationDataReflection.Descriptor,
			AchievementReflection.Descriptor,
			ActivityReflection.Descriptor,
			ActivityBpReflection.Descriptor,
			ActivityOnlineRewardReflection.Descriptor,
			RechargeRebateReflection.Descriptor,
			ActivityGrowthFundReflection.Descriptor,
			WeekMonthCardReflection.Descriptor,
			ItemOutputMoniterReflection.Descriptor,
			ActivityRankReflection.Descriptor,
			ActivitySignReflection.Descriptor,
			ActivityTaskReflection.Descriptor,
			AvatarDecorationReflection.Descriptor,
			BattleReflection.Descriptor,
			BattleInfinitePoiReflection.Descriptor,
			BattleSeasonReflection.Descriptor,
			BattleSettlementReflection.Descriptor,
			BattleTowerReflection.Descriptor,
			ChatReflection.Descriptor,
			DecorationReflection.Descriptor,
			DropReflection.Descriptor,
			FriendReflection.Descriptor,
			FunctionReflection.Descriptor,
			ItemReflection.Descriptor,
			LotteryTableReflection.Descriptor,
			MailReflection.Descriptor,
			MediaSubscribeReflection.Descriptor,
			MissionReflection.Descriptor,
			ParamReflection.Descriptor,
			RoleReflection.Descriptor,
			SettingReflection.Descriptor,
			ShopReflection.Descriptor,
			SignReflection.Descriptor,
			SkinReflection.Descriptor,
			TreasureChestReflection.Descriptor,
			TroopReflection.Descriptor,
			GachaBoxReflection.Descriptor,
			UserBaseReflection.Descriptor,
			PopUpPackageReflection.Descriptor,
			BuffReflection.Descriptor,
			ActivitySocialFissionReflection.Descriptor,
			ActivityOpenServerCelebrationReflection.Descriptor,
			BdUnlockReflection.Descriptor,
			ActivityBattleLimitDropReflection.Descriptor,
			BattleSurvivalReflection.Descriptor,
			ReputationReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserData), UserData.Parser, new string[46]
			{
				"Base", "Item", "UserParam", "UserMail", "Decoration", "UserRole", "UserTroops", "UserSetting", "UserShops", "UserTreasureChest",
				"UserMission", "UserSkin", "UserFriend", "SignRewardList", "UserTower", "UserAchievementList", "UserDrop", "UserAccumulationData", "UserActivityBase", "UserActivityTask",
				"UserFunctions", "UserActivityRanks", "UserActivityOnlineReward", "UserLotteryTables", "UserActivityBp", "UserInfinitePoiInfo", "UserActivitySign", "UserChat", "UserAvatarDecoration", "UserAllBattleSeasonInfo",
				"UserMediaSubscribeMap", "UserSettlements", "UserMatch", "UserRechargeRebate", "UserWeekMonthCard", "UserGachaBox", "UserActivityGrowthFund", "UserItemOutputInfo", "UserPopUpPackage", "UserSocialFissionInfo",
				"UserOpenServerCelebration", "UserBuffs", "UserBdUnlockInfo", "UserActivityBattleLimitDrop", "UserSurvivalInfo", "UserReputation"
			}, null, null, null)
		}));
	}
}
