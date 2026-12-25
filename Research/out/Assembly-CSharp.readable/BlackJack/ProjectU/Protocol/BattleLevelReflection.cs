using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BattleLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleLevelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFCYXR0bGVMZXZlbC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8iEQoPQmF0dGxlQ2FuY2VsUmVxIiEK\r\n            D0JhdHRsZUNhbmNlbEFjaxIOCgZSZXN1bHQYASABKAUi+AEKH0JhdHRsZUZv\r\n            cm1hdGlvbkFyY2hpdmVVcGRhdGVSZXESIgoaQmF0dGxlRm9ybWF0aW9uQXJj\r\n            aGl2ZVR5cGUYAiABKAUSGAoQRm9ybWF0aW9uQ2hhcklkcxgDIAMoBRIWCg5C\r\n            YXR0bGVBc3Npc3RJZBgEIAEoBRIfChdGb3JjZUFjdGlvbk9yZGVyQ2hhcklk\r\n            cxgFIAMoBRJeCg5SZUluZm9yY2VJdGVtcxgBIAMoCzJGLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9QbGF5ZXJUZWFtQmF0dGxlRm9ybWF0aW9u\r\n            UmVJbmZvcmNlSXRlbSKIAgofQmF0dGxlRm9ybWF0aW9uQXJjaGl2ZVVwZGF0\r\n            ZUFjaxIOCgZSZXN1bHQYASABKAUSIgoaQmF0dGxlRm9ybWF0aW9uQXJjaGl2\r\n            ZVR5cGUYAiABKAUSGAoQRm9ybWF0aW9uQ2hhcklkcxgDIAMoBRIWCg5CYXR0\r\n            bGVBc3Npc3RJZBgEIAEoBRIfChdGb3JjZUFjdGlvbk9yZGVyQ2hhcklkcxgF\r\n            IAMoBRJeCg5SZUluZm9yY2VJdGVtcxgGIAMoCzJGLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9QbGF5ZXJUZWFtQmF0dGxlRm9ybWF0aW9uUmVJ\r\n            bmZvcmNlSXRlbSIoChJHZXRCYXR0bGVSZWNvcmRSZXESEgoKSW5zdGFuY2VJ\r\n            ZBgBIAEoBCJ2ChJHZXRCYXR0bGVSZWNvcmRBY2sSDgoGUmVzdWx0GAEgASgF\r\n            EhIKCkluc3RhbmNlSWQYAiABKAQSPAoGUmVjb3JkGAMgASgLMiwuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZCI/ChRTaGFy\r\n            ZUJhdHRsZVJlY29yZFJlcRISCgpJbnN0YW5jZUlkGAEgASgDEhMKC0Rlc3Rp\r\n            bmF0aW9uGAIgASgFIk8KFFNoYXJlQmF0dGxlUmVjb3JkQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRISCgpJbnN0YW5jZUlkGAIgASgDEhMKC0Rlc3RpbmF0aW9uGAMg\r\n            ASgFIqgDCihDaGVja0NoYXJhY3RlckNsaWVudFNlcnZlckNvbnNpc3RlbmN5\r\n            UmVxElAKB01lbWJlcnMYASADKAsyPy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvUGxheWVyVGVhbUJhdHRsZUZvcm1hdGlvbk1lbWJlchIVCg1C\r\n            YXR0bGVTY2VuZUlkGAIgASgFElYKCkZhYmFvSXRlbXMYAyADKAsyQi5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvUGxheWVyVGVhbUJhdHRsZUZv\r\n            cm1hdGlvbkZhQmFvSXRlbRJbCgxIdWFuU2hvdUl0ZW0YBCABKAsyRS5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvUGxheWVyVGVhbUJhdHRsZUZv\r\n            cm1hdGlvbkh1YW5TaG91SXRlbRJeCg5SZUluZm9yY2VJdGVtcxgFIAMoCzJG\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9QbGF5ZXJUZWFtQmF0\r\n            dGxlRm9ybWF0aW9uUmVJbmZvcmNlSXRlbSI6CihDaGVja0NoYXJhY3RlckNs\r\n            aWVudFNlcnZlckNvbnNpc3RlbmN5QWNrEg4KBlJlc3VsdBgBIAEoBSIuChhD\r\n            b21tb25CYXR0bGVSZWNvcmRHZXRSZXESEgoKSW5zdGFuY2VJZBgBIAEoBCJ8\r\n            ChhDb21tb25CYXR0bGVSZWNvcmRHZXRBY2sSDgoGUmVzdWx0GAEgASgFEhIK\r\n            Ckluc3RhbmNlSWQYAiABKAQSPAoGUmVjb3JkGAMgASgLMiwuQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZGIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(BattleCancelReq), BattleCancelReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleCancelAck), BattleCancelAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleFormationArchiveUpdateReq), BattleFormationArchiveUpdateReq.Parser, new string[5] { "BattleFormationArchiveType", "FormationCharIds", "BattleAssistId", "ForceActionOrderCharIds", "ReInforceItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleFormationArchiveUpdateAck), BattleFormationArchiveUpdateAck.Parser, new string[6] { "Result", "BattleFormationArchiveType", "FormationCharIds", "BattleAssistId", "ForceActionOrderCharIds", "ReInforceItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetBattleRecordReq), GetBattleRecordReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetBattleRecordAck), GetBattleRecordAck.Parser, new string[3] { "Result", "InstanceId", "Record" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShareBattleRecordReq), ShareBattleRecordReq.Parser, new string[2] { "InstanceId", "Destination" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShareBattleRecordAck), ShareBattleRecordAck.Parser, new string[3] { "Result", "InstanceId", "Destination" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CheckCharacterClientServerConsistencyReq), CheckCharacterClientServerConsistencyReq.Parser, new string[5] { "Members", "BattleSceneId", "FabaoItems", "HuanShouItem", "ReInforceItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CheckCharacterClientServerConsistencyAck), CheckCharacterClientServerConsistencyAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CommonBattleRecordGetReq), CommonBattleRecordGetReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CommonBattleRecordGetAck), CommonBattleRecordGetAck.Parser, new string[3] { "Result", "InstanceId", "Record" }, null, null, null)
		}));
	}
}
