using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ChatReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL2NoYXQucHJvdG8SC3Byb3RvX2NzbXNnGhhtZXNzYWdlL2Vy" + "cm9yX2NvZGUucHJvdG8aEW9iamVjdC9jaGF0LnByb3RvImAKDUZyaWVuZENo" + "YXRNc2cSLwoJbXNnRGV0YWlsGAEgASgLMhwucHJvdG9fb2JqZWN0LkNoYXRN" + "c2dDb250ZW50EgwKBHRpbWUYAiABKAMSEAoIQnViYmxlSWQYAyABKAUiSAoL" + "VXNlckNoYXRCb3gSDwoHZnJvbVVpZBgBIAEoDRIoCgRtc2dzGAIgAygLMhou" + "cHJvdG9fY3Ntc2cuRnJpZW5kQ2hhdE1zZyKLAQoXQ1NfRnJpZW5kX0NoYXRf" + "U2VuZF9Nc2cSDQoFdG9VaWQYASABKA0SLwoJbXNnRGV0YWlsGAIgASgLMhwu" + "cHJvdG9fb2JqZWN0LkNoYXRNc2dDb250ZW50EjAKEGludmFsaWRQYXJzZUNv" + "ZGUYBCABKA4yFi5wcm90b19jc21zZy5FcnJvckNvZGUiOQoXU0NfRnJpZW5k" + "X0NoYXRfU2VuZF9Nc2cSDwoHZXJyQ29kZRgBIAEoBRINCgV0b1VpZBgCIAEo" + "DSJHChlTQ19GcmllbmRfQ2hhdF9Nc2dfTm90aWZ5EioKCGNoYXRCb3hzGAEg" + "AygLMhgucHJvdG9fY3Ntc2cuVXNlckNoYXRCb3giKQoVQ1NfR2V0Q2hhdFJv" + "b21JbmZvUmVxEhAKCHJvb21UeXBlGAEgAygFIrwBChVTQ19HZXRDaGF0Um9v" + "bUluZm9Sc3ASDwoHZXJyQ29kZRgBIAEoBRIQCghyb29tVHlwZRgCIAMoBRIy" + "Cg13b3JsZFJvb21JbmZvGAMgAygLMhsucHJvdG9fb2JqZWN0LldvcmxkUm9v" + "bUluZm8SMAoMdGVhbVJvb21JbmZvGAQgAygLMhoucHJvdG9fb2JqZWN0LlRl" + "YW1Sb29tSW5mbxIaChJjdXJyZW50V29ybGRSb29tSWQYBSABKAUiOgoWQ1Nf" + "Sm9pbkNoYXRSb29tSW5mb1JlcRIQCghyb29tVHlwZRgBIAEoBRIOCgZyb29t" + "SWQYAiABKAUioQEKFlNDX0pvaW5DaGF0Um9vbUluZm9Sc3ASDwoHZXJyQ29k" + "ZRgBIAEoBRIQCghyb29tVHlwZRgCIAEoBRIyCg13b3JsZFJvb21JbmZvGAMg" + "ASgLMhsucHJvdG9fb2JqZWN0LldvcmxkUm9vbUluZm8SMAoMdGVhbVJvb21J" + "bmZvGAQgASgLMhoucHJvdG9fb2JqZWN0LlRlYW1Sb29tSW5mbyKTAQoVQ1Nf" + "Um9vbUNoYXRTZW5kTXNnUmVxEg4KBnJvb21JZBgBIAEoBRIQCghyb29tVHlw" + "ZRgCIAEoBRImCgNtc2cYAyABKAsyGS5wcm90b19vYmplY3QuUm9vbUNoYXRN" + "c2cSMAoQaW52YWxpZFBhcnNlQ29kZRgEIAEoDjIWLnByb3RvX2NzbXNnLkVy" + "cm9yQ29kZSJKChVTQ19Sb29tQ2hhdFNlbmRNc2dSc3ASDwoHZXJyQ29kZRgB" + "IAEoBRIOCgZyb29tSWQYAiABKAUSEAoIcm9vbVR5cGUYAyABKAUiYgoVU0Nf" + "Um9vbUNoYXRTZW5kTXNnTnRmEg4KBnJvb21JZBgBIAEoBRIQCghyb29tVHlw" + "ZRgCIAEoBRInCgRtc2dzGAMgAygLMhkucHJvdG9fb2JqZWN0LlJvb21DaGF0" + "TXNnIjcKE1NDX0xlYXZlQ2hhdFJvb21OdGYSDgoGcm9vbUlkGAEgASgFEhAK" + "CHJvb21UeXBlGAIgASgFIigKEVNDX0NoYXRCYW5UaW1lTnRmEhMKC2NoYXRC" + "YW5UaW1lGAEgASgDQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[2]
		{
			ErrorCodeReflection.Descriptor,
			ProtoObject.ChatReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[14]
		{
			new GeneratedClrTypeInfo(typeof(FriendChatMsg), FriendChatMsg.Parser, new string[3] { "MsgDetail", "Time", "BubbleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserChatBox), UserChatBox.Parser, new string[2] { "FromUid", "Msgs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Friend_Chat_Send_Msg), CS_Friend_Chat_Send_Msg.Parser, new string[3] { "ToUid", "MsgDetail", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Friend_Chat_Send_Msg), SC_Friend_Chat_Send_Msg.Parser, new string[2] { "ErrCode", "ToUid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Friend_Chat_Msg_Notify), SC_Friend_Chat_Msg_Notify.Parser, new string[1] { "ChatBoxs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetChatRoomInfoReq), CS_GetChatRoomInfoReq.Parser, new string[1] { "RoomType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetChatRoomInfoRsp), SC_GetChatRoomInfoRsp.Parser, new string[5] { "ErrCode", "RoomType", "WorldRoomInfo", "TeamRoomInfo", "CurrentWorldRoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_JoinChatRoomInfoReq), CS_JoinChatRoomInfoReq.Parser, new string[2] { "RoomType", "RoomId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_JoinChatRoomInfoRsp), SC_JoinChatRoomInfoRsp.Parser, new string[4] { "ErrCode", "RoomType", "WorldRoomInfo", "TeamRoomInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RoomChatSendMsgReq), CS_RoomChatSendMsgReq.Parser, new string[4] { "RoomId", "RoomType", "Msg", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RoomChatSendMsgRsp), SC_RoomChatSendMsgRsp.Parser, new string[3] { "ErrCode", "RoomId", "RoomType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RoomChatSendMsgNtf), SC_RoomChatSendMsgNtf.Parser, new string[3] { "RoomId", "RoomType", "Msgs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LeaveChatRoomNtf), SC_LeaveChatRoomNtf.Parser, new string[2] { "RoomId", "RoomType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ChatBanTimeNtf), SC_ChatBanTimeNtf.Parser, new string[1] { "ChatBanTime" }, null, null, null)
		}));
	}
}
