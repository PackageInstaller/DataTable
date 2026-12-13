using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class MailReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MailReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpNYWlsLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byK3AQoVUHJvTWFpbEF0dGFjaG1lbnRJbmZvEhIK\r\n            Ckluc3RhbmNlSWQYASABKAQSPwoKQXR0YWNobWVudBgCIAMoCzIrLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJJChBBZGRD\r\n            dXJyZW5jeVJ1bGVzGAMgAygLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0FkZEN1cnJlbmN5UnVsZSINCgtNYWlsc0dldFJlcSJCCgtNYWls\r\n            c0dldEFjaxIzCgVNYWlscxgBIAMoCzIkLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9NYWlsIkEKCk1haWxBZGROdGYSMwoFTWFpbHMYASADKAsy\r\n            JC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvTWFpbCIhCgtNYWls\r\n            UmVhZFJlcRISCgpJbnN0YW5jZUlkGAEgASgEIjEKC01haWxSZWFkQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRISCgpJbnN0YW5jZUlkGAIgASgEIioKFE1haWxBdHRh\r\n            Y2htZW50R2V0UmVxEhIKCkluc3RhbmNlSWQYASABKAQifAoUTWFpbEF0dGFj\r\n            aG1lbnRHZXRBY2sSDgoGUmVzdWx0GAEgASgFEhIKCkluc3RhbmNlSWQYAiAB\r\n            KAQSQAoESW5mbxgDIAEoCzIyLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9NYWlsQXR0YWNobWVudEluZm8iGQoXTWFpbEF0dGFjaG1lbnRHZXRB\r\n            bGxSZXEibAoXTWFpbEF0dGFjaG1lbnRHZXRBbGxBY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEkEKBUluZm9zGAIgAygLMjIuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb01haWxBdHRhY2htZW50SW5mbyIkCg1NYWlsUmVtb3ZlUmVxEhMK\r\n            C0luc3RhbmNlSWRzGAEgAygEIlUKDU1haWxSZW1vdmVBY2sSDgoGUmVzdWx0\r\n            GAEgASgFEhMKC0luc3RhbmNlSWRzGAIgAygEEh8KF1JlbW92ZVN1Y2Vzc0lu\r\n            c3RhbmNlSWRzGAMgAygEIhYKFE1haWxSZW1vdmVBbGxSZWFkUmVxIiYKFE1h\r\n            aWxSZW1vdmVBbGxSZWFkQWNrEg4KBlJlc3VsdBgBIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[14]
		{
			new GeneratedClrTypeInfo(typeof(ProMailAttachmentInfo), ProMailAttachmentInfo.Parser, new string[3] { "InstanceId", "Attachment", "AddCurrencyRules" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailsGetReq), MailsGetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailsGetAck), MailsGetAck.Parser, new string[1] { "Mails" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAddNtf), MailAddNtf.Parser, new string[1] { "Mails" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailReadReq), MailReadReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailReadAck), MailReadAck.Parser, new string[2] { "Result", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAttachmentGetReq), MailAttachmentGetReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAttachmentGetAck), MailAttachmentGetAck.Parser, new string[3] { "Result", "InstanceId", "Info" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAttachmentGetAllReq), MailAttachmentGetAllReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAttachmentGetAllAck), MailAttachmentGetAllAck.Parser, new string[2] { "Result", "Infos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailRemoveReq), MailRemoveReq.Parser, new string[1] { "InstanceIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailRemoveAck), MailRemoveAck.Parser, new string[3] { "Result", "InstanceIds", "RemoveSucessInstanceIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailRemoveAllReadReq), MailRemoveAllReadReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailRemoveAllReadAck), MailRemoveAllReadAck.Parser, new string[1] { "Result" }, null, null, null)
		}));
	}
}
