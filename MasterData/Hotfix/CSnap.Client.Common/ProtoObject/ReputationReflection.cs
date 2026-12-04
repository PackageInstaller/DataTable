using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ReputationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ReputationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdvYmplY3QvcmVwdXRhdGlvbi5wcm90bxIMcHJvdG9fb2JqZWN0IqIBChZV" + "c2VyUmVwdXRhdGlvbkJlaGF2aW9yEioKBGJhc2UYASABKAsyHC5wcm90b19v" + "YmplY3QuUmVwdXRhdGlvbkJhc2USFAoMc2NvcmVfY2hhbmdlGAIgASgFEhMK" + "C2FwcGVhbF90aW1lGAMgASgDEhwKFGFwcGVhbF9yZXNwb25zZV90aW1lGAQg" + "ASgDEhMKC3Njb3JlX2FmdGVyGAUgASgFInQKDlJlcHV0YXRpb25CYXNlEgoK" + "AmlkGAEgASgFEhYKDmVmZmVjdGl2ZV90aW1lGAMgASgDEhcKD2V4cGlyYXRp" + "b25fdGltZRgEIAEoAxIXCg9zZXR0bGVtZW50X2d1aWQYBSABKAQSDAoEZ3Vp" + "ZBgHIAEoBEIXWhVweC9wcm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserReputationBehavior), UserReputationBehavior.Parser, new string[5] { "Base", "ScoreChange", "AppealTime", "AppealResponseTime", "ScoreAfter" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ReputationBase), ReputationBase.Parser, new string[5] { "Id", "EffectiveTime", "ExpirationTime", "SettlementGuid", "Guid" }, null, null, null)
		}));
	}
}
