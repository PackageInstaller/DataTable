using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class ActivityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFkYi9hY3Rpdml0eS5wcm90bxIIcHJvdG9fZGIaFW9iamVjdC9hY3Rpdml0" + "eS5wcm90bxoWZGIvYWN0aXZpdHlfdGFzay5wcm90bxoWZGIvYWN0aXZpdHlf" + "cmFuay5wcm90byJEChBVc2VyQWN0aXZpdHlCYXNlEjAKDGFjdGl2aXR5TGlz" + "dBgBIAMoCzIaLnByb3RvX29iamVjdC5BY3Rpdml0eUluZm9CE1oRcHgvcHJv" + "dG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[3]
		{
			ProtoObject.ActivityReflection.Descriptor,
			ActivityTaskReflection.Descriptor,
			ActivityRankReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserActivityBase), UserActivityBase.Parser, new string[1] { "ActivityList" }, null, null, null)
		}));
	}
}
