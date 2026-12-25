using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GlobalEventReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GlobalEventReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFHbG9iYWxFdmVudC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8iaAoQUHJvQ2hhc21Ob2RlSW5mbxIO\r\n            CgZOb2RlSWQYASABKAUSEwoLSXNDb21wbGV0ZWQYAiABKAgSGAoQQm9zc0tp\r\n            bGxlclVzZXJJZBgDIAEoCRIVCg1Db21wbGV0ZWRUaW1lGAQgASgDIpcBCgxQ\r\n            cm9DaGFzbUluZm8SDwoHQ2hhc21JZBgBIAEoBRIUCgxDdXJyZW50UG9pbnQY\r\n            AiABKAMSPAoFTm9kZXMYAyADKAsyLS5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQ2hhc21Ob2RlSW5mbxIRCglTdGFydFRpbWUYBCABKAMSDwoH\r\n            RW5kVGltZRgFIAEoAyIeChxHZXRHbG9iYWxFdmVudE9mQ2hhc21JbmZvUmVx\r\n            ImwKHEdldEdsb2JhbEV2ZW50T2ZDaGFzbUluZm9BY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEjwKCUNoYXNtSW5mbxgCIAEoCzIpLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9DaGFzbUluZm8iZAoVQ2hhc21Ob2RlQ29tcGxldGVkTnRm\r\n            Eg8KB0NoYXNtSWQYASABKAUSDgoGTm9kZUlkGAIgASgFEhMKC0lzQ29tcGxl\r\n            dGVkGAMgASgIEhUKDUNvbXBsZXRlZFRpbWUYBCABKAMiWQoZR2xvYmFsRXZl\r\n            bnRPZkNoYXNtSW5mb050ZhI8CglDaGFzbUluZm8YAiABKAsyKS5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQ2hhc21JbmZvIjgKFUdldENoYXNt\r\n            Tm9kZVJld2FyZFJlcRIPCgdDaGFzbUlkGAEgASgFEg4KBk5vZGVJZBgCIAEo\r\n            BSKKAQoVR2V0Q2hhc21Ob2RlUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRIP\r\n            CgdDaGFzbUlkGAIgASgFEg4KBk5vZGVJZBgDIAEoBRJACgtPdXRwdXRJdGVt\r\n            cxgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJ\r\n            dGVtSW5mbyI9ChJTdWJtaXRDaGFzbUl0ZW1SZXESFgoOU3VibWl0SXRlbUNv\r\n            dXQYASABKAUSDwoHQ2hhc21JZBgCIAEoBSKPAQoSU3VibWl0Q2hhc21JdGVt\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIWCg5TdWJtaXRJdGVtQ291dBgCIAEoBRIP\r\n            CgdDaGFzbUlkGAQgASgFEkAKC091dHB1dEl0ZW1zGAMgAygLMisuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvIksKElByb0No\r\n            YXNtU3VibWl0SW5mbxIOCgZVc2VySWQYASABKAkSDAoETmFtZRgDIAEoCRIX\r\n            Cg9TdWJtaXRJdGVtQ291bnQYAiABKAUiXgoWQ2hhc21TdWJtaXRJdGVtSW5m\r\n            b050ZhJECgtTdWJtaXRJbmZvcxgBIAMoCzIvLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9DaGFzbVN1Ym1pdEluZm8iRgoeQ2hhc21Cb3NzTm9k\r\n            ZUtpbGxlckNvbXBldGVkTnRmEg4KBk5vZGVJZBgBIAEoBRIUCgxraWxsZXJV\r\n            c2VySWQYAiABKAkiTQoNQ2hhc21TdGFydE50ZhI8CglDaGFzbUluZm8YASAB\r\n            KAsyKS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQ2hhc21JbmZv\r\n            Ih4KC0NoYXNtRW5kTnRmEg8KB0NoYXNtSWQYASABKAViBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[15]
		{
			new GeneratedClrTypeInfo(typeof(ProChasmNodeInfo), ProChasmNodeInfo.Parser, new string[4] { "NodeId", "IsCompleted", "BossKillerUserId", "CompletedTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProChasmInfo), ProChasmInfo.Parser, new string[5] { "ChasmId", "CurrentPoint", "Nodes", "StartTime", "EndTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetGlobalEventOfChasmInfoReq), GetGlobalEventOfChasmInfoReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetGlobalEventOfChasmInfoAck), GetGlobalEventOfChasmInfoAck.Parser, new string[2] { "Result", "ChasmInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChasmNodeCompletedNtf), ChasmNodeCompletedNtf.Parser, new string[4] { "ChasmId", "NodeId", "IsCompleted", "CompletedTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GlobalEventOfChasmInfoNtf), GlobalEventOfChasmInfoNtf.Parser, new string[1] { "ChasmInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetChasmNodeRewardReq), GetChasmNodeRewardReq.Parser, new string[2] { "ChasmId", "NodeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetChasmNodeRewardAck), GetChasmNodeRewardAck.Parser, new string[4] { "Result", "ChasmId", "NodeId", "OutputItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SubmitChasmItemReq), SubmitChasmItemReq.Parser, new string[2] { "SubmitItemCout", "ChasmId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SubmitChasmItemAck), SubmitChasmItemAck.Parser, new string[4] { "Result", "SubmitItemCout", "ChasmId", "OutputItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProChasmSubmitInfo), ProChasmSubmitInfo.Parser, new string[3] { "UserId", "Name", "SubmitItemCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChasmSubmitItemInfoNtf), ChasmSubmitItemInfoNtf.Parser, new string[1] { "SubmitInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChasmBossNodeKillerCompetedNtf), ChasmBossNodeKillerCompetedNtf.Parser, new string[2] { "NodeId", "killerUserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChasmStartNtf), ChasmStartNtf.Parser, new string[1] { "ChasmInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChasmEndNtf), ChasmEndNtf.Parser, new string[1] { "ChasmId" }, null, null, null)
		}));
	}
}
