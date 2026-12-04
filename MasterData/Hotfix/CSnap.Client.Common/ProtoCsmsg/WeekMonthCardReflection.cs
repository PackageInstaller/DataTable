using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class WeekMonthCardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static WeekMonthCardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1tZXNzYWdlL3dlZWtfbW9udGhfY2FyZC5wcm90bxILcHJvdG9fY3Ntc2ca" + "IW9iamVjdC93ZWVrX21vbnRoX2NhcmRfaW5mby5wcm90byIqChdDU19TZXRX" + "ZWVrTW9udGhDYXJkSW5mbxIPCgdpc1BvcHVwGAEgASgIIj0KF1NDX1NldFdl" + "ZWtNb250aENhcmRJbmZvEhEKCWVycm9yQ29kZRgBIAEoBRIPCgdpc1BvcHVw" + "GAIgASgIIl0KGlNDX1dlZWtNb250aENhcmRJbmZvTm90aWZ5Ei4KBWNhcmRz" + "GAEgAygLMh8ucHJvdG9fb2JqZWN0LldlZWtNb250aENhcmRJbmZvEg8KB2lz" + "UG9wdXAYAiABKAgilQEKE1dlZWtNb250aENhcmRSZXdhcmQSDgoGY2FyZElk" + "GAEgASgFEj4KB3Jld2FyZHMYAyADKAsyLS5wcm90b19jc21zZy5XZWVrTW9u" + "dGhDYXJkUmV3YXJkLlJld2FyZHNFbnRyeRouCgxSZXdhcmRzRW50cnkSCwoD" + "a2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASJxCiVTQ19XZWVrTW9udGhD" + "YXJkSW5zdGFudGx5UmV3YXJkTm90aWZ5EjQKCnJld2FyZEluZm8YASABKAsy" + "IC5wcm90b19jc21zZy5XZWVrTW9udGhDYXJkUmV3YXJkEhIKCmV4cGlyZVRp" + "bWUYAiABKAMiVAohU0NfV2Vla01vbnRoQ2FyZERhaWx5UmV3YXJkTm90aWZ5" + "Ei8KBWNhcmRzGAEgAygLMiAucHJvdG9fY3Ntc2cuV2Vla01vbnRoQ2FyZFJl" + "d2FyZEIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { WeekMonthCardInfoReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(CS_SetWeekMonthCardInfo), CS_SetWeekMonthCardInfo.Parser, new string[1] { "IsPopup" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SetWeekMonthCardInfo), SC_SetWeekMonthCardInfo.Parser, new string[2] { "ErrorCode", "IsPopup" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_WeekMonthCardInfoNotify), SC_WeekMonthCardInfoNotify.Parser, new string[2] { "Cards", "IsPopup" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeekMonthCardReward), WeekMonthCardReward.Parser, new string[2] { "CardId", "Rewards" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_WeekMonthCardInstantlyRewardNotify), SC_WeekMonthCardInstantlyRewardNotify.Parser, new string[2] { "RewardInfo", "ExpireTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_WeekMonthCardDailyRewardNotify), SC_WeekMonthCardDailyRewardNotify.Parser, new string[1] { "Cards" }, null, null, null)
		}));
	}
}
