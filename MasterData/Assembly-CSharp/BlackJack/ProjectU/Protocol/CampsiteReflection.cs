using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CampsiteReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CampsiteReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5DYW1wc2l0ZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iFgoUQ2FtcFBsYXllckxldmVsVXBSZXEi\r\n            ZAoUQ2FtcFBsYXllckxldmVsVXBBY2sSDgoGUmVzdWx0GAEgASgFEjwKB1Jl\r\n            d2FyZHMYAiADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmFnSXRlbUluZm8ibgoNQ2FtcERpYWxvZ1JlcRIZChFPcGVyYXRpb25JbkNh\r\n            bXBJZBgBIAEoBRIXCg9SZWZyZXNoSW5DYW1wSWQYAiABKAUSFAoMQ2hhcklu\r\n            Q2FtcElkGAMgASgFEhMKC1NlbGVjdEluZGV4GAQgASgFIrwBCg1DYW1wRGlh\r\n            bG9nQWNrEg4KBlJlc3VsdBgBIAEoBRIZChFPcGVyYXRpb25JbkNhbXBJZBgC\r\n            IAEoBRIXCg9SZWZyZXNoSW5DYW1wSWQYAyABKAUSFAoMQ2hhckluQ2FtcElk\r\n            GAQgASgFEhMKC1NlbGVjdEluZGV4GAUgASgFEjwKB1Jld2FyZHMYBiADKAsy\r\n            Ky5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8i\r\n            JwoQUGxheUNhbXBTdGFnZVJlcRITCgtDYW1wU3RhZ2VJZBgBIAEoBSI3ChBQ\r\n            bGF5Q2FtcFN0YWdlQWNrEg4KBlJlc3VsdBgBIAEoBRITCgtDYW1wU3RhZ2VJ\r\n            ZBgCIAEoBSK0AQoVQ2FtcERpYWxvZ0NvbXBsZXRlTnRmEhkKEU9wZXJhdGlv\r\n            bkluQ2FtcElkGAEgASgFEhcKD1JlZnJlc2hJbkNhbXBJZBgCIAEoBRIUCgxD\r\n            aGFySW5DYW1wSWQYAyABKAUSEwoLU2VsZWN0SW5kZXgYBCABKAUSPAoHUmV3\r\n            YXJkcxgFIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YWdJdGVtSW5mbyIwChlSZWNlaXZlQ2FtcEdyb3VwUmV3YXJkUmVxEhMKC0Nh\r\n            bXBHcm91cElkGAEgASgFIn4KGVJlY2VpdmVDYW1wR3JvdXBSZXdhcmRBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEhMKC0NhbXBHcm91cElkGAIgASgFEjwKB1Jld2Fy\r\n            ZHMYAyADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFn\r\n            SXRlbUluZm8iHwoNQ2FtcFNlbGVjdFJlcRIOCgZDYW1wSWQYASABKAUiLwoN\r\n            Q2FtcFNlbGVjdEFjaxIOCgZSZXN1bHQYASABKAUSDgoGQ2FtcElkGAIgASgF\r\n            IiUKEkNhbXBNdXNpY1NlbGVjdFJlcRIPCgdNdXNpY0lkGAIgASgFIjUKEkNh\r\n            bXBNdXNpY1NlbGVjdEFjaxIOCgZSZXN1bHQYASABKAUSDwoHTXVzaWNJZBgC\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(CampPlayerLevelUpReq), CampPlayerLevelUpReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampPlayerLevelUpAck), CampPlayerLevelUpAck.Parser, new string[2] { "Result", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampDialogReq), CampDialogReq.Parser, new string[4] { "OperationInCampId", "RefreshInCampId", "CharInCampId", "SelectIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampDialogAck), CampDialogAck.Parser, new string[6] { "Result", "OperationInCampId", "RefreshInCampId", "CharInCampId", "SelectIndex", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayCampStageReq), PlayCampStageReq.Parser, new string[1] { "CampStageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayCampStageAck), PlayCampStageAck.Parser, new string[2] { "Result", "CampStageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampDialogCompleteNtf), CampDialogCompleteNtf.Parser, new string[5] { "OperationInCampId", "RefreshInCampId", "CharInCampId", "SelectIndex", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ReceiveCampGroupRewardReq), ReceiveCampGroupRewardReq.Parser, new string[1] { "CampGroupId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ReceiveCampGroupRewardAck), ReceiveCampGroupRewardAck.Parser, new string[3] { "Result", "CampGroupId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampSelectReq), CampSelectReq.Parser, new string[1] { "CampId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampSelectAck), CampSelectAck.Parser, new string[2] { "Result", "CampId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampMusicSelectReq), CampMusicSelectReq.Parser, new string[1] { "MusicId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CampMusicSelectAck), CampMusicSelectAck.Parser, new string[2] { "Result", "MusicId" }, null, null, null)
		}));
	}
}
