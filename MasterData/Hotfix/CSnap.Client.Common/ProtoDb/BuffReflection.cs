using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class BuffReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BuffReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9idWZmLnByb3RvEghwcm90b19kYhoRb2JqZWN0L2J1ZmYucHJvdG8i" + "LgoJVXNlckJ1ZmZzEiEKBWJ1ZmZzGAEgAygLMhIucHJvdG9fZGIuVXNlckJ1" + "ZmYifwoIVXNlckJ1ZmYSEQoJYnVmZl9ndWlkGAEgASgEEgoKAmlkGAIgASgF" + "Eg8KB2VuZFRpbWUYAyABKAMSDQoFY291bnQYBCABKAUSDgoGc291cmNlGAUg" + "ASgFEhEKCXNvdXJjZV9pZBgGIAEoBBIRCglzZWFzb25faWQYCiABKAVCE1oR" + "cHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.BuffReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserBuffs), UserBuffs.Parser, new string[1] { "Buffs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserBuff), UserBuff.Parser, new string[7] { "BuffGuid", "Id", "EndTime", "Count", "Source", "SourceId", "SeasonId" }, null, null, null)
		}));
	}
}
