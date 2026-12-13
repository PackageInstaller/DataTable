using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class SecretsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SecretsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg1TZWNyZXRzLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wa\r\n            EkNvbW1vbkRlZmluZS5wcm90byJYChhTZWNyZXRzRGFpbHlDb3B5U3RhcnRS\r\n            ZXESEAoIQ29weVR5cGUYASABKAUSEQoJU2VjdGlvbklkGAIgASgFEhcKD0Ns\r\n            aXF1ZU1pc3Npb25JZBgDIAEoBSKyAQoYU2VjcmV0c0RhaWx5Q29weVN0YXJ0\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIQCghDb3B5VHlwZRgCIAEoBRIRCglTZWN0\r\n            aW9uSWQYAyABKAUSSAoPQmF0dGxlQmVnaW5JbmZvGAQgASgLMi8uQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZUJlZ2luSW5mbxIXCg9D\r\n            bGlxdWVNaXNzaW9uSWQYBSABKAUi7QEKG1NlY3JldHNEYWlseUNvcHlGaW5p\r\n            c2hlZFJlcRIQCghDb3B5VHlwZRgBIAEoBRIRCglTZWN0aW9uSWQYAiABKAUS\r\n            QgoMQmF0dGxlUmVwb3J0GAMgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNzSW5mbxgEIAEo\r\n            CzI0LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVTdGF0\r\n            aXN0aWNzSW5mbxIXCg9DbGlxdWVNaXNzaW9uSWQYBSABKAUizQMKG1NlY3Jl\r\n            dHNEYWlseUNvcHlGaW5pc2hlZEFjaxIOCgZSZXN1bHQYASABKAUSEAoIQ29w\r\n            eVR5cGUYAiABKAUSEQoJU2VjdGlvbklkGAMgASgFEg0KBUlzV2luGAQgASgI\r\n            EhcKD0JhdHRsZVRyZWFzdXJlcxgFIAMoBRIWCg5BY2hpZXZlbWVudElkcxgG\r\n            IAMoBRJFChBDb21wbGV0ZWRSZXdhcmRzGAcgAygLMisuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkEKDERhaWx5UmV3YXJk\r\n            cxgIIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJ\r\n            dGVtSW5mbxIXCg9DbGlxdWVNaXNzaW9uSWQYCSABKAUSRwoSTm92aWNlU3Bl\r\n            ZWRSZXdhcmRzGAogAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0JhZ0l0ZW1JbmZvEk0KEEZyaWVuZFJld2FyZEluZm8YCyABKAsyMy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvRnJpZW5kQWlkUmV3YXJk\r\n            SW5mbyJVChhTZWNyZXRzRGFpbHlDb3B5U3dlZXBSZXESEAoIQ29weVR5cGUY\r\n            ASABKAUSEQoJU2VjdGlvbklkGAIgASgFEhQKDFVzZVN3ZWVwSXRlbRgDIAEo\r\n            CCK4AgoYU2VjcmV0c0RhaWx5Q29weVN3ZWVwQWNrEg4KBlJlc3VsdBgBIAEo\r\n            BRIQCghDb3B5VHlwZRgCIAEoBRIRCglTZWN0aW9uSWQYAyABKAUSRQoQQ29t\r\n            cGxldGVkUmV3YXJkcxgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9CYWdJdGVtSW5mbxJBCgxEYWlseVJld2FyZHMYBSADKAsyKy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SFAoM\r\n            VXNlU3dlZXBJdGVtGAYgASgIEkcKEk5vdmljZVNwZWVkUmV3YXJkcxgHIAMo\r\n            CzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5m\r\n            byJAChpTZWNyZXRzU3Bpcml0TGlnaHRTd2VlcFJlcRIVCg1TcGlyaXRMaWdo\r\n            dElkGAIgASgFEgsKA051bRgDIAEoBSKOAQoaU2VjcmV0c1NwaXJpdExpZ2h0\r\n            U3dlZXBBY2sSDgoGUmVzdWx0GAEgASgFEhUKDVNwaXJpdExpZ2h0SWQYAiAB\r\n            KAUSCwoDTnVtGAMgASgFEjwKB1Jld2FyZHMYBCADKAsyKy5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopyStartReq), SecretsDailyCopyStartReq.Parser, new string[3] { "CopyType", "SectionId", "CliqueMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopyStartAck), SecretsDailyCopyStartAck.Parser, new string[5] { "Result", "CopyType", "SectionId", "BattleBeginInfo", "CliqueMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopyFinishedReq), SecretsDailyCopyFinishedReq.Parser, new string[5] { "CopyType", "SectionId", "BattleReport", "StatisticsInfo", "CliqueMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopyFinishedAck), SecretsDailyCopyFinishedAck.Parser, new string[11]
			{
				"Result", "CopyType", "SectionId", "IsWin", "BattleTreasures", "AchievementIds", "CompletedRewards", "DailyRewards", "CliqueMissionId", "NoviceSpeedRewards",
				"FriendRewardInfo"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopySweepReq), SecretsDailyCopySweepReq.Parser, new string[3] { "CopyType", "SectionId", "UseSweepItem" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsDailyCopySweepAck), SecretsDailyCopySweepAck.Parser, new string[7] { "Result", "CopyType", "SectionId", "CompletedRewards", "DailyRewards", "UseSweepItem", "NoviceSpeedRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsSpiritLightSweepReq), SecretsSpiritLightSweepReq.Parser, new string[2] { "SpiritLightId", "Num" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SecretsSpiritLightSweepAck), SecretsSpiritLightSweepAck.Parser, new string[4] { "Result", "SpiritLightId", "Num", "Rewards" }, null, null, null)
		}));
	}
}
