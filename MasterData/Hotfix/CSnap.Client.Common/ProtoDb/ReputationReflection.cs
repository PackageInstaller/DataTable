using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ReputationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ReputationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNkYi9yZXB1dGF0aW9uLnByb3RvEghwcm90b19kYiLSAgoOVXNlclJlcHV0" + "YXRpb24SGAoQcmVwdXRhdGlvbl9zY29yZRgBIAEoBRI3Cg1iZWhhdmlvcl9s" + "aXN0GAIgAygLMiAucHJvdG9fZGIuVXNlclJlcHV0YXRpb25CZWhhdmlvchJA" + "ChRiZWhhdmlvcl9zdGF0aWNfbGlzdBgDIAMoCzIiLnByb3RvX2RiLlJlcHV0" + "YXRpb25CZWhhdmlvclN0YXRpYxIzCgtwdW5pc2hfbGlzdBgEIAMoCzIeLnBy" + "b3RvX2RiLlVzZXJSZXB1dGF0aW9uUHVuaXNoEkEKDWdhaW5lZF9yZXdhcmQY" + "BSADKAsyKi5wcm90b19kYi5Vc2VyUmVwdXRhdGlvbi5HYWluZWRSZXdhcmRF" + "bnRyeRozChFHYWluZWRSZXdhcmRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFs" + "dWUYAiABKAM6AjgBIpkBCg5SZXB1dGF0aW9uQmFzZRIKCgJpZBgBIAEoBRIW" + "Cg5lZmZlY3RpdmVfdGltZRgDIAEoAxIXCg9leHBpcmF0aW9uX3RpbWUYBCAB" + "KAMSFwoPc2V0dGxlbWVudF9ndWlkGAUgASgEEhEKCWJhdHRsZV9pZBgGIAEo" + "BRIMCgRndWlkGAcgASgEEhAKCG5vdGlmaWVkGAggASgIIp4BChZVc2VyUmVw" + "dXRhdGlvbkJlaGF2aW9yEiYKBGJhc2UYASABKAsyGC5wcm90b19kYi5SZXB1" + "dGF0aW9uQmFzZRIUCgxzY29yZV9jaGFuZ2UYAiABKAUSEwoLYXBwZWFsX3Rp" + "bWUYAyABKAMSHAoUYXBwZWFsX3Jlc3BvbnNlX3RpbWUYBCABKAMSEwoLc2Nv" + "cmVfYWZ0ZXIYBSABKAUibwoYUmVwdXRhdGlvbkJlaGF2aW9yU3RhdGljEgoK" + "AmlkGAEgASgFEhcKD2xhc3RfcmVzZXRfdGltZRgCIAEoAxIUCgxhY3RpdmVf" + "Y291bnQYAyABKAUSGAoQdHJpZ2dlcl9wcm9ncmVzcxgEIAEoBSI+ChRVc2Vy" + "UmVwdXRhdGlvblB1bmlzaBImCgRiYXNlGAEgASgLMhgucHJvdG9fZGIuUmVw" + "dXRhdGlvbkJhc2VCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserReputation), UserReputation.Parser, new string[5] { "ReputationScore", "BehaviorList", "BehaviorStaticList", "PunishList", "GainedReward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ReputationBase), ReputationBase.Parser, new string[7] { "Id", "EffectiveTime", "ExpirationTime", "SettlementGuid", "BattleId", "Guid", "Notified" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserReputationBehavior), UserReputationBehavior.Parser, new string[5] { "Base", "ScoreChange", "AppealTime", "AppealResponseTime", "ScoreAfter" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ReputationBehaviorStatic), ReputationBehaviorStatic.Parser, new string[4] { "Id", "LastResetTime", "ActiveCount", "TriggerProgress" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserReputationPunish), UserReputationPunish.Parser, new string[1] { "Base" }, null, null, null)
		}));
	}
}
