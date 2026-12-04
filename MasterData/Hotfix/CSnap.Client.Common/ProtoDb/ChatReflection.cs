using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class ChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ChatReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9jaGF0LnByb3RvEghwcm90b19kYhoRb2JqZWN0L2NoYXQucHJvdG8i" + "XgoNRnJpZW5kQ2hhdE1zZxIMCgR0aW1lGAIgASgDEhAKCEJ1YmJsZUlkGAMg" + "ASgFEi0KB2NvbnRlbnQYBCABKAsyHC5wcm90b19vYmplY3QuQ2hhdE1zZ0Nv" + "bnRlbnQiRQoLVXNlckNoYXRCb3gSDwoHZnJvbVVpZBgBIAEoDRIlCgRtc2dz" + "GAIgAygLMhcucHJvdG9fZGIuRnJpZW5kQ2hhdE1zZyKMAQoIVXNlckNoYXQS" + "NgoKY2hhdEJveE1hcBgBIAMoCzIiLnByb3RvX2RiLlVzZXJDaGF0LkNoYXRC" + "b3hNYXBFbnRyeRpICg9DaGF0Qm94TWFwRW50cnkSCwoDa2V5GAEgASgNEiQK" + "BXZhbHVlGAIgASgLMhUucHJvdG9fZGIuVXNlckNoYXRCb3g6AjgBQhNaEXB4" + "L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.ChatReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(FriendChatMsg), FriendChatMsg.Parser, new string[3] { "Time", "BubbleId", "Content" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserChatBox), UserChatBox.Parser, new string[2] { "FromUid", "Msgs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserChat), UserChat.Parser, new string[1] { "ChatBoxMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
