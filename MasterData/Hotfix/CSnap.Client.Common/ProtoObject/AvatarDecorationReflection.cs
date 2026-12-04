using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class AvatarDecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AvatarDecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch5vYmplY3QvYXZhdGFyX2RlY29yYXRpb24ucHJvdG8SDHByb3RvX29iamVj" + "dCJRChRBdmF0YXJEZWNvcmF0aW9uTGlzdBI5ChFhdmF0YXJEZWNvcmF0aW9u" + "cxgBIAMoCzIeLnByb3RvX29iamVjdC5BdmF0YXJEZWNvcmF0aW9uIn4KEEF2" + "YXRhckRlY29yYXRpb24SCgoCSWQYASABKAUSDQoFaXNOZXcYBCABKAgSEgoK" + "ZXhwaXJlVGltZRgFIAEoAxITCgtsYXN0QWRkVGltZRgGIAEoBRIYChBleHBl" + "cmllbmNlQ2FyZElkGAcgASgFEgwKBGd1aWQYCCABKARCF1oVcHgvcHJvdG8v" + "cHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(AvatarDecorationList), AvatarDecorationList.Parser, new string[1] { "AvatarDecorations" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AvatarDecoration), AvatarDecoration.Parser, new string[6] { "Id", "IsNew", "ExpireTime", "LastAddTime", "ExperienceCardId", "Guid" }, null, null, null)
		}));
	}
}
