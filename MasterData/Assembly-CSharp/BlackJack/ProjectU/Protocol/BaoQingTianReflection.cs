using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BaoQingTianReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BaoQingTianReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFCYW9RaW5nVGlhbi5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8iVQoeQmFvUWluZ1RpYW5RdWVzdGlv\r\n            bkNvbXBsZXRlUmVxEg4KBkNhc2VJZBgBIAEoBRISCgpRdWVzdGlvbklkGAIg\r\n            ASgFEg8KB0NsdWVJZHMYAyADKAUiZQoeQmFvUWluZ1RpYW5RdWVzdGlvbkNv\r\n            bXBsZXRlQWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZDYXNlSWQYAiABKAUSEgoK\r\n            UXVlc3Rpb25JZBgDIAEoBRIPCgdDbHVlSWRzGAQgAygFIjAKHkJhb1FpbmdU\r\n            aWFuQ291cnRCYXR0bGVTdGFydFJlcRIOCgZDYXNlSWQYASABKAUiigEKHkJh\r\n            b1FpbmdUaWFuQ291cnRCYXR0bGVTdGFydEFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DgoGQ2FzZUlkGAIgASgFEkgKD0JhdHRsZUJlZ2luSW5mbxgDIAEoCzIvLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8i\r\n            wwEKH0Jhb1FpbmdUaWFuQ291cnRCYXR0bGVGaW5pc2hSZXESDgoGQ2FzZUlk\r\n            GAEgASgFEkIKDEJhdHRsZVJlcG9ydBgCIAEoCzIsLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0lu\r\n            Zm8YAyABKAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0\r\n            dGxlU3RhdGlzdGljc0luZm8ijQEKH0Jhb1FpbmdUaWFuQ291cnRCYXR0bGVG\r\n            aW5pc2hBY2sSDgoGUmVzdWx0GAEgASgFEg4KBkNhc2VJZBgCIAEoBRINCgVJ\r\n            c1dpbhgDIAEoCBI7CgZSZXdhcmQYBCADKAsyKy5CbGFja0phY2suUHJvamVj\r\n            dFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8iPAoiQmFvUWluZ1RpYW5Cb29r\r\n            RGlhbG9ndWVDb21wbGV0ZVJlcRIWCg5Cb29rRGlhbG9ndWVJZBgBIAEoBSJM\r\n            CiJCYW9RaW5nVGlhbkJvb2tEaWFsb2d1ZUNvbXBsZXRlQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIWCg5Cb29rRGlhbG9ndWVJZBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(BaoQingTianQuestionCompleteReq), BaoQingTianQuestionCompleteReq.Parser, new string[3] { "CaseId", "QuestionId", "ClueIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianQuestionCompleteAck), BaoQingTianQuestionCompleteAck.Parser, new string[4] { "Result", "CaseId", "QuestionId", "ClueIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianCourtBattleStartReq), BaoQingTianCourtBattleStartReq.Parser, new string[1] { "CaseId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianCourtBattleStartAck), BaoQingTianCourtBattleStartAck.Parser, new string[3] { "Result", "CaseId", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianCourtBattleFinishReq), BaoQingTianCourtBattleFinishReq.Parser, new string[3] { "CaseId", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianCourtBattleFinishAck), BaoQingTianCourtBattleFinishAck.Parser, new string[4] { "Result", "CaseId", "IsWin", "Reward" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianBookDialogueCompleteReq), BaoQingTianBookDialogueCompleteReq.Parser, new string[1] { "BookDialogueId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BaoQingTianBookDialogueCompleteAck), BaoQingTianBookDialogueCompleteAck.Parser, new string[2] { "Result", "BookDialogueId" }, null, null, null)
		}));
	}
}
