using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class AvatarDecorationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AvatarDecorationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpkYi9hdmF0YXJfZGVjb3JhdGlvbi5wcm90bxIIcHJvdG9fZGIaHm9iamVj" + "dC9hdmF0YXJfZGVjb3JhdGlvbi5wcm90byLMAQoUVXNlckF2YXRhckRlY29y" + "YXRpb24SVAoTYXZhdGFyRGVjb3JhdGlvbk1hcBgBIAMoCzI3LnByb3RvX2Ri" + "LlVzZXJBdmF0YXJEZWNvcmF0aW9uLkF2YXRhckRlY29yYXRpb25NYXBFbnRy" + "eRpeChhBdmF0YXJEZWNvcmF0aW9uTWFwRW50cnkSCwoDa2V5GAEgASgFEjEK" + "BXZhbHVlGAIgASgLMiIucHJvdG9fb2JqZWN0LkF2YXRhckRlY29yYXRpb25M" + "aXN0OgI4AUITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.AvatarDecorationReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserAvatarDecoration), UserAvatarDecoration.Parser, new string[1] { "AvatarDecorationMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
