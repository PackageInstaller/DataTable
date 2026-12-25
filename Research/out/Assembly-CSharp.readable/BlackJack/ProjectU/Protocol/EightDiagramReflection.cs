using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class EightDiagramReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static EightDiagramReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJFaWdodERpYWdyYW0ucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIj0KGkVpZ2h0RGlhZ3JhbUJhdHRs\r\n            ZVN0YXJ0UmVxEg8KB0xldmVsSWQYASABKAUSDgoGSXNIYXJkGAIgASgIIpEB\r\n            ChpFaWdodERpYWdyYW1CYXR0bGVTdGFydEFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DwoHTGV2ZWxJZBgCIAEoBRIOCgZJc0hhcmQYAyABKAgSQgoJQmVnaW5JbmZv\r\n            GAQgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRs\r\n            ZUJlZ2luSW5mbyLKAQobRWlnaHREaWFncmFtQmF0dGxlRmluaXNoUmVxEg8K\r\n            B0xldmVsSWQYASABKAUSDgoGSXNIYXJkGAIgASgIEjwKBlJlY29yZBgDIAEo\r\n            CzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVSZWNv\r\n            cmQSTAoOU3RhdGlzdGljc0luZm8YBCABKAsyNC5CbGFja0phY2suUHJvamVj\r\n            dFUuUHJvdG9jb2wuUHJvQmF0dGxlU3RhdGlzdGljc0luZm8ijAEKG0VpZ2h0\r\n            RGlhZ3JhbUJhdHRsZUZpbmlzaEFjaxIOCgZSZXN1bHQYASABKAUSDwoHTGV2\r\n            ZWxJZBgCIAEoBRIOCgZJc0hhcmQYAyABKAgSPAoHUmV3YXJkcxgEIAMoCzIr\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyIs\r\n            ChlFaWdodERpYWdyYW1MZXZlbFJlc2V0UmVxEg8KB0xldmVsSWQYASABKAUi\r\n            PAoZRWlnaHREaWFncmFtTGV2ZWxSZXNldEFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DwoHTGV2ZWxJZBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(EightDiagramBattleStartReq), EightDiagramBattleStartReq.Parser, new string[2] { "LevelId", "IsHard" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EightDiagramBattleStartAck), EightDiagramBattleStartAck.Parser, new string[4] { "Result", "LevelId", "IsHard", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EightDiagramBattleFinishReq), EightDiagramBattleFinishReq.Parser, new string[4] { "LevelId", "IsHard", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EightDiagramBattleFinishAck), EightDiagramBattleFinishAck.Parser, new string[4] { "Result", "LevelId", "IsHard", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EightDiagramLevelResetReq), EightDiagramLevelResetReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(EightDiagramLevelResetAck), EightDiagramLevelResetAck.Parser, new string[2] { "Result", "LevelId" }, null, null, null)
		}));
	}
}
