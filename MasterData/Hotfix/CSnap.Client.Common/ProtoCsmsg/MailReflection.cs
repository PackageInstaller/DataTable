using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class MailReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MailReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL21haWwucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3QvbWFp" + "bC5wcm90byIoChRDU19QdWxsX01haWxfUmVxdWVzdBIQCghjYXRlZ29yeRgB" + "IAEoBSI0Cg9DU19Db2xsZWN0X01haWwSDgoGbWFpbElkGAEgASgEEhEKCXRv" + "Q29sbGVjdBgCIAEoCCIgCg5DU19EZWxldGVfTWFpbBIOCgZtYWlsSWQYASAB" + "KAQiJgoSQ1NfRGVsZXRlX0FsbF9NYWlsEhAKCGNhdGVnb3J5GAEgASgFIiMK" + "EUNTX1JlY2VpdmVfUmV3YXJkEg4KBm1haWxJZBgBIAEoBCIpChVDU19SZWNl" + "aXZlX0FsbF9SZXdhcmQSEAoIY2F0ZWdvcnkYASABKAUiHgoMQ1NfUmVhZF9N" + "YWlsEg4KBm1haWxJZBgBIAEoBCJjChRTQ19QdWxsX01haWxfUmVxdWVzdBIR" + "CgllcnJvckNvZGUYASABKAUSEAoIY2F0ZWdvcnkYAiABKAUSJgoEZGF0YRgD" + "IAMoCzIYLnByb3RvX29iamVjdC5NYWlsRGV0YWlsIl4KD1NDX0NvbGxlY3Rf" + "TWFpbBIRCgllcnJvckNvZGUYASABKAUSDgoGbWFpbElkGAIgASgEEhEKCXRv" + "Q29sbGVjdBgDIAEoCBIVCg1uZXdFeHBpcmVUaW1lGAQgASgDIjYKEVNDX1Jl" + "Y2VpdmVfUmV3YXJkEhEKCWVycm9yQ29kZRgBIAEoBRIOCgZtYWlsSWQYAiAB" + "KAQiMwoOU0NfRGVsZXRlX01haWwSEQoJZXJyb3JDb2RlGAEgASgFEg4KBm1h" + "aWxJZBgCIAEoBCJKChJTQ19EZWxldGVfQWxsX01haWwSEQoJZXJyb3JDb2Rl" + "GAEgASgFEhAKCGNhdGVnb3J5GAIgASgFEg8KB21haWxJZHMYAyADKAQiTQoV" + "U0NfUmVjZWl2ZV9BbGxfUmV3YXJkEhEKCWVycm9yQ29kZRgBIAEoBRIQCghj" + "YXRlZ29yeRgCIAEoBRIPCgdtYWlsSWRzGAMgAygEIjEKDFNDX1JlYWRfTWFp" + "bBIRCgllcnJvckNvZGUYASABKAUSDgoGbWFpbElkGAIgASgEIpcBChJTQ19O" + "ZXdfTWFpbF9Ob3RpZnkSNwoEZGF0YRgBIAMoCzIpLnByb3RvX2NzbXNnLlND" + "X05ld19NYWlsX05vdGlmeS5EYXRhRW50cnkSGwoTcXVlc3Rpb25uYWlyZU1h" + "aWxJZBgCIAMoBBorCglEYXRhRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVl" + "GAIgASgFOgI4AUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.MailReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[15]
		{
			new GeneratedClrTypeInfo(typeof(CS_Pull_Mail_Request), CS_Pull_Mail_Request.Parser, new string[1] { "Category" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Collect_Mail), CS_Collect_Mail.Parser, new string[2] { "MailId", "ToCollect" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Delete_Mail), CS_Delete_Mail.Parser, new string[1] { "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Delete_All_Mail), CS_Delete_All_Mail.Parser, new string[1] { "Category" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Receive_Reward), CS_Receive_Reward.Parser, new string[1] { "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Receive_All_Reward), CS_Receive_All_Reward.Parser, new string[1] { "Category" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Read_Mail), CS_Read_Mail.Parser, new string[1] { "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Pull_Mail_Request), SC_Pull_Mail_Request.Parser, new string[3] { "ErrorCode", "Category", "Data" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Collect_Mail), SC_Collect_Mail.Parser, new string[4] { "ErrorCode", "MailId", "ToCollect", "NewExpireTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Receive_Reward), SC_Receive_Reward.Parser, new string[2] { "ErrorCode", "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Delete_Mail), SC_Delete_Mail.Parser, new string[2] { "ErrorCode", "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Delete_All_Mail), SC_Delete_All_Mail.Parser, new string[3] { "ErrorCode", "Category", "MailIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Receive_All_Reward), SC_Receive_All_Reward.Parser, new string[3] { "ErrorCode", "Category", "MailIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Read_Mail), SC_Read_Mail.Parser, new string[2] { "ErrorCode", "MailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_New_Mail_Notify), SC_New_Mail_Notify.Parser, new string[2] { "Data", "QuestionnaireMailId" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
