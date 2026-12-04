using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class DecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhtZXNzYWdlL2RlY29yYXRpb24ucHJvdG8SC3Byb3RvX2NzbXNnGhdvYmpl" + "Y3QvZGVjb3JhdGlvbi5wcm90byJDChVTQ19TeW5jVXNlckRlY29yYXRpb24S" + "KgoEZGF0YRgBIAEoCzIcLnByb3RvX29iamVjdC5Vc2VyRGVjb3JhdGlvbiJI" + "ChNTQ19EZWNvcmF0aW9uTm90aWZ5EjEKC2RlY29yYXRpb25zGAEgAygLMhwu" + "cHJvdG9fb2JqZWN0LkRlY29yYXRpb25JbmZvIioKEkNTX0FwcGx5RGVjb3Jh" + "dGlvbhIUCgxkZWNvcmF0aW9uSWQYASABKAUiPQoSU0NfQXBwbHlEZWNvcmF0" + "aW9uEhEKCWVycm9yQ29kZRgBIAEoBRIUCgxkZWNvcmF0aW9uSWQYAiABKAUi" + "TAoUQ1NfVXBkYXRlVXNlclNob3dpbmcSHwoXYWNoaWV2ZW1lbnRNZWRhbFNo" + "b3dpbmcYASADKAUSEwoLcm9sZVNob3dpbmcYAiADKAUiXwoUU0NfVXBkYXRl" + "VXNlclNob3dpbmcSEQoJZXJyb3JDb2RlGAEgASgFEh8KF2FjaGlldmVtZW50" + "TWVkYWxTaG93aW5nGAIgAygFEhMKC3JvbGVTaG93aW5nGAMgAygFIikKEUNT" + "X0xvb2tEZWNvcmF0aW9uEhQKDGRlY29yYXRpb25JZBgBIAEoBSIyChlTQ19O" + "b3RpZnlFeHBpcmVEZWNvcmF0aW9uEhUKDWRlY29yYXRpb25JZHMYASADKAUi" + "ogEKFUNTX1Rha2VPblJvbGVTa2luU2hvdxINCgVpbmRleBgBIAEoBRIUCgxy" + "b2xlX3NraW5faWQYAiABKAUSGQoRbG9hZGluZ19ib3JkZXJfaWQYAyABKAUS" + "EQoJaXNfYnJva2VuGAQgASgIEhYKDndlYXBvbl9za2luX2lkGAUgASgFEh4K" + "FndlYXBvbl92YXJpYW50X3NraW5faWQYBiABKAUitgEKFVNDX1Rha2VPblJv" + "bGVTa2luU2hvdxINCgVpbmRleBgBIAEoBRIUCgxyb2xlX3NraW5faWQYAiAB" + "KAUSGQoRbG9hZGluZ19ib3JkZXJfaWQYAyABKAUSEgoKZXJyb3JfY29kZRgE" + "IAEoBRIRCglpc19icm9rZW4YBSABKAgSFgoOd2VhcG9uX3NraW5faWQYBiAB" + "KAUSHgoWd2VhcG9uX3ZhcmlhbnRfc2tpbl9pZBgHIAEoBSIqChFDU19QbGF5" + "RGVjb3JhdGlvbhIVCg1kZWNvcmF0aW9uX2lkGAEgASgFInAKGlNDX1BsYXlQ" + "ZXJzb25hbGl6ZWRHZXN0dXJlEhYKDnBsYXllcl91c2VyX2lkGAEgASgNEhUK" + "DWRlY29yYXRpb25faWQYAiABKAUSDwoHYW5pbV9pZBgDIAEoBRISCgplcnJv" + "cl9jb2RlGAQgASgFIh0KG0NTX0dhaW5Eb3dubG9hZEFsbFJlc1Jld2FyZCKm" + "AQobU0NfR2FpbkRvd25sb2FkQWxsUmVzUmV3YXJkEkQKBnJld2FyZBgBIAMo" + "CzI0LnByb3RvX2NzbXNnLlNDX0dhaW5Eb3dubG9hZEFsbFJlc1Jld2FyZC5S" + "ZXdhcmRFbnRyeRISCgplcnJvcl9jb2RlGAIgASgFGi0KC1Jld2FyZEVudHJ5" + "EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiMwoZQ1NfUGVyc29u" + "YWxpdHlTaG93aW5nTGlrZRIWCg50YXJnZXRfdXNlcl9pZBgBIAEoDSJGChlT" + "Q19QZXJzb25hbGl0eVNob3dpbmdMaWtlEhYKDnRhcmdldF91c2VyX2lkGAEg" + "ASgNEhEKCWVycm9yQ29kZRgCIAEoBUIWWhRweC9wcm90by9wcm90b19jc21z" + "Z2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.DecorationReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[16]
		{
			new GeneratedClrTypeInfo(typeof(SC_SyncUserDecoration), SC_SyncUserDecoration.Parser, new string[1] { "Data" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DecorationNotify), SC_DecorationNotify.Parser, new string[1] { "Decorations" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ApplyDecoration), CS_ApplyDecoration.Parser, new string[1] { "DecorationId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ApplyDecoration), SC_ApplyDecoration.Parser, new string[2] { "ErrorCode", "DecorationId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UpdateUserShowing), CS_UpdateUserShowing.Parser, new string[2] { "AchievementMedalShowing", "RoleShowing" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateUserShowing), SC_UpdateUserShowing.Parser, new string[3] { "ErrorCode", "AchievementMedalShowing", "RoleShowing" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookDecoration), CS_LookDecoration.Parser, new string[1] { "DecorationId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyExpireDecoration), SC_NotifyExpireDecoration.Parser, new string[1] { "DecorationIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_TakeOnRoleSkinShow), CS_TakeOnRoleSkinShow.Parser, new string[6] { "Index", "RoleSkinId", "LoadingBorderId", "IsBroken", "WeaponSkinId", "WeaponVariantSkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_TakeOnRoleSkinShow), SC_TakeOnRoleSkinShow.Parser, new string[7] { "Index", "RoleSkinId", "LoadingBorderId", "ErrorCode", "IsBroken", "WeaponSkinId", "WeaponVariantSkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PlayDecoration), CS_PlayDecoration.Parser, new string[1] { "DecorationId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PlayPersonalizedGesture), SC_PlayPersonalizedGesture.Parser, new string[4] { "PlayerUserId", "DecorationId", "AnimId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainDownloadAllResReward), CS_GainDownloadAllResReward.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainDownloadAllResReward), SC_GainDownloadAllResReward.Parser, new string[2] { "Reward", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_PersonalityShowingLike), CS_PersonalityShowingLike.Parser, new string[1] { "TargetUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PersonalityShowingLike), SC_PersonalityShowingLike.Parser, new string[2] { "TargetUserId", "ErrorCode" }, null, null, null)
		}));
	}
}
