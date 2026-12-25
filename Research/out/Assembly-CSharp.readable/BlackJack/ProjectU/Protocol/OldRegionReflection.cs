using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class OldRegionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static OldRegionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9PbGRSZWdpb24ucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIioKF09sZFJlZ2lvbkJhdHRsZVN0YXJ0\r\n            UmVxEg8KB0xldmVsSWQYASABKAUifgoXT2xkUmVnaW9uQmF0dGxlU3RhcnRB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSQgoJQmVnaW5J\r\n            bmZvGAMgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            dHRsZUJlZ2luSW5mbyK3AQoYT2xkUmVnaW9uQmF0dGxlRmluaXNoUmVxEg8K\r\n            B0xldmVsSWQYASABKAUSPAoGUmVjb3JkGAIgASgLMiwuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNz\r\n            SW5mbxgDIAEoCzI0LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YXR0bGVTdGF0aXN0aWNzSW5mbyLpAgoYT2xkUmVnaW9uQmF0dGxlRmluaXNo\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIgASgFEg0KBUlzV2lu\r\n            GAMgASgIEkEKDEZpcnN0UmV3YXJkcxgEIAMoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxI8CgdSZXdhcmRzGAUgAygL\r\n            MisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZv\r\n            Eg0KBVNjb3JlGAYgASgFEkcKEkFjaGlldmVtZW50UmV3YXJkcxgHIAMoCzIr\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJE\r\n            Cg9UcmVhc3VyZVJld2FyZHMYCCADKAsyKy5CbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2wuUHJvQmFnSXRlbUluZm8iJAoRT2xkUmVnaW9uU3dlZXBSZXES\r\n            DwoHTGV2ZWxJZBgBIAEoBSK/AQoRT2xkUmVnaW9uU3dlZXBBY2sSDgoGUmVz\r\n            dWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSQAoLUGFzc1Jld2FyZHMYAyAD\r\n            KAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUlu\r\n            Zm8SRwoSQWNoaWV2ZW1lbnRSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(OldRegionBattleStartReq), OldRegionBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldRegionBattleStartAck), OldRegionBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldRegionBattleFinishReq), OldRegionBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldRegionBattleFinishAck), OldRegionBattleFinishAck.Parser, new string[8] { "Result", "LevelId", "IsWin", "FirstRewards", "Rewards", "Score", "AchievementRewards", "TreasureRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldRegionSweepReq), OldRegionSweepReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldRegionSweepAck), OldRegionSweepAck.Parser, new string[4] { "Result", "LevelId", "PassRewards", "AchievementRewards" }, null, null, null)
		}));
	}
}
