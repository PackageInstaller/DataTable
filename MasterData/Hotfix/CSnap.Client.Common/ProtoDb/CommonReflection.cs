using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class CommonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CommonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg9kYi9jb21tb24ucHJvdG8SCHByb3RvX2RiIioKB1ZlY3RvcjMSCQoBeBgB" + "IAEoAhIJCgF5GAIgASgCEgkKAXoYAyABKAJCE1oRcHgvcHJvdG8vcHJvdG9f" + "ZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(Vector3), Vector3.Parser, new string[3] { "X", "Y", "Z" }, null, null, null)
		}));
	}
}
