using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CommentProtocolReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CommentProtocolReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVDb21tZW50UHJvdG9jb2wucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIjgKEUNoYXJDb21tZW50R2V0\r\n            UmVxEg4KBkNoYXJJZBgBIAEoBRITCgtDb21tZW50VHlwZRgCIAEoBSJ6ChFD\r\n            aGFyQ29tbWVudEdldEFjaxIOCgZSZXN1bHQYASABKAUSEwoLQ29tbWVudFR5\r\n            cGUYAiABKAUSQAoLQ2hhckNvbW1lbnQYAyABKAsyKy5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQ2hhckNvbW1lbnQiMQoOQ2hhckNvbW1lbnRS\r\n            ZXESDgoGQ2hhcklkGAEgASgFEg8KB0NvbnRlbnQYAiABKAkiMAoOQ2hhckNv\r\n            bW1lbnRBY2sSDgoGUmVzdWx0GAEgASgFEg4KBkNoYXJJZBgCIAEoBSI9ChdD\r\n            aGFyQ29tbWVudEVudHJ5TGlrZVJlcRIOCgZDaGFySWQYASABKAUSEgoKSW5z\r\n            dGFuY2VJZBgCIAEoBCJNChdDaGFyQ29tbWVudEVudHJ5TGlrZUFjaxIOCgZS\r\n            ZXN1bHQYASABKAUSDgoGQ2hhcklkGAIgASgFEhIKCkluc3RhbmNlSWQYAyAB\r\n            KARiBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(CharCommentGetReq), CharCommentGetReq.Parser, new string[2] { "CharId", "CommentType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CharCommentGetAck), CharCommentGetAck.Parser, new string[3] { "Result", "CommentType", "CharComment" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CharCommentReq), CharCommentReq.Parser, new string[2] { "CharId", "Content" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CharCommentAck), CharCommentAck.Parser, new string[2] { "Result", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CharCommentEntryLikeReq), CharCommentEntryLikeReq.Parser, new string[2] { "CharId", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CharCommentEntryLikeAck), CharCommentEntryLikeAck.Parser, new string[3] { "Result", "CharId", "InstanceId" }, null, null, null)
		}));
	}
}
