using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdvYmplY3QvZGVjb3JhdGlvbi5wcm90bxIMcHJvdG9fb2JqZWN0Il8KDkRl" + "Y29yYXRpb25JbmZvEgoKAmlkGAEgASgFEhIKCmV4cGlyZVRpbWUYAiABKAMS" + "EwoLbGFzdEFkZFRpbWUYAyABKAUSGAoQZXhwZXJpZW5jZUNhcmRJZBgEIAEo" + "BSKdAQoOVXNlckRlY29yYXRpb24SKwoFb3duZWQYASADKAsyHC5wcm90b19v" + "YmplY3QuRGVjb3JhdGlvbkluZm8SEwoLY2hhdEZyYW1lSWQYAiABKAUSFgoO" + "ZGVjb3JhdGlvblJlZHMYAyADKAUSHgoWZ2FpbmVkX2Rvd25sb2FkX3Jld2Fy" + "ZBgFIAEoCBIRCglsaWtlX3VzZXIYBiADKA0q7gEKDkRlY29yYXRpb25UeXBl" + "EhEKDURFQ19UWVBFX05VTEwQABIRCg1ERUNfVFlQRV9IRUFEEAESEgoOREVD" + "X1RZUEVfRlJBTUUQAhIZChVERUNfVFlQRV9QUk9GSUxFX0NBUkQQAxIYChRE" + "RUNfVFlQRV9DSEFUX0JVQkJMRRAEEhYKEkRFQ19UWVBFX0hvbm9yaWZpYxAF" + "EhoKFkRFQ19UWVBFX0xvYWRpbmdCb3JkZXIQBhIWChJERUNfVFlQRV9OYW1l" + "cGxhdGUQBxIhCh1ERUNfVFlQRV9QZXJzb25hbGl6ZWRHZXN0dXJlcxAIQhda" + "FXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(DecorationType) }, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(DecorationInfo), DecorationInfo.Parser, new string[4] { "Id", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserDecoration), UserDecoration.Parser, new string[5] { "Owned", "ChatFrameId", "DecorationReds", "GainedDownloadReward", "LikeUser" }, null, null, null)
		}));
	}
}
