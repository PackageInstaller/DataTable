using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BuffReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BuffReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvYnVmZi5wcm90bxIMcHJvdG9fb2JqZWN0IlcKBEJ1ZmYSCgoC" + "aWQYASABKAUSEAoIYnVmZlR5cGUYAiABKAUSEQoJYnVmZl9ndWlkGAMgASgE" + "Eg8KB2VuZFRpbWUYBCABKAMSDQoFY291bnQYBSABKAVCF1oVcHgvcHJvdG8v" + "cHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(Buff), Buff.Parser, new string[5] { "Id", "BuffType", "BuffGuid", "EndTime", "Count" }, null, null, null)
		}));
	}
}
