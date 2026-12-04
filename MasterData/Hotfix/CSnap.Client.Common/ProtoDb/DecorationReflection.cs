using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class DecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNkYi9kZWNvcmF0aW9uLnByb3RvEghwcm90b19kYhoSZGIvdXNlcl9iYXNl" + "LnByb3RvIm0KDkRlY29yYXRpb25JbmZvEgwKBGd1aWQYASABKAQSCgoCaWQY" + "AiABKAUSEgoKZXhwaXJlVGltZRgDIAEoAxITCgtsYXN0QWRkVGltZRgEIAEo" + "BRIYChBleHBlcmllbmNlQ2FyZElkGAUgASgFIq0BCg5Vc2VyRGVjb3JhdGlv" + "bhInCgVvd25lZBgBIAMoCzIYLnByb3RvX2RiLkRlY29yYXRpb25JbmZvEhMK" + "C2NoYXRGcmFtZUlkGAIgASgFEhYKDmRlY29yYXRpb25SZWRzGAMgAygFEh4K" + "FmdhaW5lZF9kb3dubG9hZF9yZXdhcmQYBSABKAgSJQodcGVyc29uYWxpdHlf" + "c2hvd2luZ19saWtlX3VzZXIYBiADKA1CE1oRcHgvcHJvdG8vcHJvdG9fZGJi" + "BnByb3RvMw=="), new FileDescriptor[1] { UserBaseReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(DecorationInfo), DecorationInfo.Parser, new string[5] { "Guid", "Id", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserDecoration), UserDecoration.Parser, new string[5] { "Owned", "ChatFrameId", "DecorationReds", "GainedDownloadReward", "PersonalityShowingLikeUser" }, null, null, null)
		}));
	}
}
