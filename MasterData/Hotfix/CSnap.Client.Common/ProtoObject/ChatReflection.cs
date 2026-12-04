using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ChatReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvY2hhdC5wcm90bxIMcHJvdG9fb2JqZWN0GhFvYmplY3QvdXNl" + "ci5wcm90byJACg1Xb3JsZFJvb21JbmZvEg4KBnJvb21JZBgBIAEoBRIQCghy" + "b29tTmFtZRgCIAEoCRINCgVpc0hvdBgDIAEoCCI6ChJDaGF0Um9vbU1lbWJl" + "ckluZm8SCwoDdWlkGAEgASgNEhcKD3ZvaWNlU3dpdGNoSW5mbxgCIAEoBSJj" + "CgxUZWFtUm9vbUluZm8SDgoGcm9vbUlkGAEgASgFEhAKCHJvb21UeXBlGAIg" + "ASgFEjEKB21lbWJlcnMYAyADKAsyIC5wcm90b19vYmplY3QuQ2hhdFJvb21N" + "ZW1iZXJJbmZvIoABCg5DaGF0TXNnQ29udGVudBIPCgdtc2dUeXBlGAEgASgF" + "Eg8KB2NvbnRlbnQYAiABKAkSDwoHZW1vamlJZBgDIAEoBRIOCgZpdGVtSWQY" + "BCABKAUSEgoKbmF2aWdhdGVJZBgFIAEoBRIXCg92b2ljZVN3aXRjaEluZm8Y" + "BiABKAUipQEKC1Jvb21DaGF0TXNnEjIKCHVzZXJCYXNlGAEgASgLMiAucHJv" + "dG9fb2JqZWN0LlVzZXJCYXNlU2ltcGxlU2hvdxIvCgltc2dEZXRhaWwYAiAB" + "KAsyHC5wcm90b19vYmplY3QuQ2hhdE1zZ0NvbnRlbnQSEQoJdXNlclN0YXRl" + "GAMgASgFEgwKBHRpbWUYBCABKAMSEAoIQnViYmxlSWQYBSABKAUq9QEKEUNI" + "QVRfQ0hBTk5FTF9UWVBFEhoKFkNIQVRfQ0hBTk5FTF9UWVBFX05VTEwQABIb" + "ChdDSEFUX0NIQU5ORUxfVFlQRV9XT1JMRBABEhoKFkNIQVRfQ0hBTk5FTF9U" + "WVBFX1RFQU0QAhIcChhDSEFUX0NIQU5ORUxfVFlQRV9GUklFTkQQBBIaChZD" + "SEFUX0NIQU5ORUxfVFlQRV9ST09NEAUSGAoUQ0hBVF9DSEFOTkVMX1RZUEVf" + "RFMQBhIaChZDSEFUX0NIQU5ORUxfVFlQRV9DQU1QEAcSGwoXQ0hBVF9DSEFO" + "TkVMX1RZUEVfR1VJTEQQCCrsAQoNQ0hBVF9NU0dfVFlQRRIWChJDSEFUX01T" + "R19UWVBFX05VTEwQABIWChJDSEFUX01TR19UWVBFX1RFWFQQARIXChNDSEFU" + "X01TR19UWVBFX0VNT0pJEAISIQodQ0hBVF9NU0dfVFlQRV9URUFNX0lOVklU" + "QVRJT04QAxIfChtDSEFUX01TR19UWVBFX1FVSUNLX01FU1NBR0UQBBIpCiVD" + "SEFUX01TR19UWVBFX0lURU1fT0JUQUlORURfQlJPQURDQVNUEAUSIwofQ0hB" + "VF9NU0dfVFlQRV9WT0lDRV9DSEFUX1NXSVRDSBAGKk4KD0NIQVRfVVNFUl9T" + "VEFURRIYChRDSEFUX1VTRVJfU1RBVEVfTlVMTBAAEiEKHUNIQVRfVVNFUl9T" + "VEFURV9XQVRDSElOR19HQU1FEAFCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0" + "YgZwcm90bzM="), new FileDescriptor[1] { UserReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[3]
		{
			typeof(CHAT_CHANNEL_TYPE),
			typeof(CHAT_MSG_TYPE),
			typeof(CHAT_USER_STATE)
		}, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(WorldRoomInfo), WorldRoomInfo.Parser, new string[3] { "RoomId", "RoomName", "IsHot" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChatRoomMemberInfo), ChatRoomMemberInfo.Parser, new string[2] { "Uid", "VoiceSwitchInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TeamRoomInfo), TeamRoomInfo.Parser, new string[3] { "RoomId", "RoomType", "Members" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChatMsgContent), ChatMsgContent.Parser, new string[6] { "MsgType", "Content", "EmojiId", "ItemId", "NavigateId", "VoiceSwitchInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RoomChatMsg), RoomChatMsg.Parser, new string[5] { "UserBase", "MsgDetail", "UserState", "Time", "BubbleId" }, null, null, null)
		}));
	}
}
