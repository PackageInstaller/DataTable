using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class FriendReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FriendReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg9kYi9mcmllbmQucHJvdG8SCHByb3RvX2RiIjkKCkZyaWVuZEluZm8SDgoG" + "dXNlcklkGAEgASgNEgwKBHRpbWUYAiABKAMSDQoFaXNOZXcYAyABKAgitwEK" + "ClVzZXJGcmllbmQSKAoKZnJpZW5kTGlzdBgBIAMoCzIULnByb3RvX2RiLkZy" + "aWVuZEluZm8SJwoJYmxhY2tMaXN0GAIgAygLMhQucHJvdG9fZGIuRnJpZW5k" + "SW5mbxIpCgthcHBseV9pbmZvcxgDIAMoCzIULnByb3RvX2RiLkZyaWVuZElu" + "Zm8SKwoNcmVjZW50X2JhdHRsZRgEIAMoCzIULnByb3RvX2RiLkZyaWVuZElu" + "Zm9CE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(FriendInfo), FriendInfo.Parser, new string[3] { "UserId", "Time", "IsNew" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserFriend), UserFriend.Parser, new string[4] { "FriendList", "BlackList", "ApplyInfos", "RecentBattle" }, null, null, null)
		}));
	}
}
