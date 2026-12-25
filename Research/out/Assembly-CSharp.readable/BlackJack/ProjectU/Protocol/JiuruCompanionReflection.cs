using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class JiuruCompanionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static JiuruCompanionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChRKaXVydUNvbXBhbmlvbi5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iLwocSml1cnVDb21wYW5pb25C\r\n            YXR0bGVTdGFydFJlcRIPCgdMZXZlbElkGAEgASgFIoMBChxKaXVydUNvbXBh\r\n            bmlvbkJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElk\r\n            GAIgASgFEkIKCUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8ivAEKHUppdXJ1Q29tcGFu\r\n            aW9uQmF0dGxlRmluaXNoUmVxEg8KB0xldmVsSWQYASABKAUSPAoGUmVjb3Jk\r\n            GAIgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRs\r\n            ZVJlY29yZBJMCg5TdGF0aXN0aWNzSW5mbxgDIAEoCzI0LkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVTdGF0aXN0aWNzSW5mbyKaAQod\r\n            Sml1cnVDb21wYW5pb25CYXR0bGVGaW5pc2hBY2sSDgoGUmVzdWx0GAEgASgF\r\n            Eg8KB0xldmVsSWQYAiABKAUSPAoHUmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxIaChJSZXdhcmRE\r\n            aWZmaWN1bHRpZXMYBCADKAUiKQoWSml1cnVDb21wYW5pb25Td2VlcFJlcRIP\r\n            CgdMZXZlbElkGAEgASgFIpMBChZKaXVydUNvbXBhbmlvblN3ZWVwQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIgASgFEjwKB1Jld2FyZHMYAyAD\r\n            KAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUlu\r\n            Zm8SGgoSUmV3YXJkRGlmZmljdWx0aWVzGAQgAygFIhgKFkppdXJ1Q29tcGFu\r\n            aW9uUmVzZXRSZXEiKAoWSml1cnVDb21wYW5pb25SZXNldEFjaxIOCgZSZXN1\r\n            bHQYASABKAViBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(JiuruCompanionBattleStartReq), JiuruCompanionBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionBattleStartAck), JiuruCompanionBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionBattleFinishReq), JiuruCompanionBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionBattleFinishAck), JiuruCompanionBattleFinishAck.Parser, new string[4] { "Result", "LevelId", "Rewards", "RewardDifficulties" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionSweepReq), JiuruCompanionSweepReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionSweepAck), JiuruCompanionSweepAck.Parser, new string[4] { "Result", "LevelId", "Rewards", "RewardDifficulties" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionResetReq), JiuruCompanionResetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruCompanionResetAck), JiuruCompanionResetAck.Parser, new string[1] { "Result" }, null, null, null)
		}));
	}
}
