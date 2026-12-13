using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BattleReportWallReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleReportWallReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChZCYXR0bGVSZXBvcnRXYWxsLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2waEkNvbW1vbkRlZmluZS5wcm90byIcChpHZXRCYXR0bGVSZXBv\r\n            cnRXYWxsSW5mb1JlcSLLAQoaR2V0QmF0dGxlUmVwb3J0V2FsbEluZm9BY2sS\r\n            DgoGUmVzdWx0GAEgASgFEk0KCkRhaWx5SW5mb3MYAiADKAsyOS5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlUmVwb3J0V2FsbERhaWx5\r\n            SW5mbxJOCgpXZWVrbHlJbmZvGAMgASgLMjouQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhdHRsZVJlcG9ydFdhbGxXZWVrbHlJbmZvIjgKIkdl\r\n            dEJhdHRsZVJlcG9ydFdhbGxCYXR0bGVSZWNvcmRSZXESEgoKSW5zdGFuY2VJ\r\n            ZBgBIAEoBCKFAgoiR2V0QmF0dGxlUmVwb3J0V2FsbEJhdHRsZVJlY29yZEFj\r\n            axIOCgZSZXN1bHQYASABKAUSPAoGUmVjb3JkGAIgASgLMiwuQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZBJNCgpSZXBvcnRJ\r\n            bmZvGAMgASgLMjkuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb1Bl\r\n            YWtBcmVuYUJhdHRsZVJlcG9ydEluZm8SQgoMTGV2ZWxEYW5tYWt1GAQgASgL\r\n            MiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0xldmVsRGFubWFr\r\n            dSJJCiNMaWtlQmF0dGxlUmVwb3J0V2FsbEJhdHRsZVJlY29yZFJlcRISCgpJ\r\n            bnN0YW5jZUlkGAEgASgEEg4KBklzTGlrZRgCIAEoCCJZCiNMaWtlQmF0dGxl\r\n            UmVwb3J0V2FsbEJhdHRsZVJlY29yZEFjaxIOCgZSZXN1bHQYASABKAUSEgoK\r\n            SW5zdGFuY2VJZBgCIAEoBBIOCgZJc0xpa2UYAyABKAgihgEKL0JhdHRsZVJl\r\n            cG9ydFdhbGxCYXR0bGVSZWNvcmRMZXZlbERhbm1ha3VQb3N0UmVxEhIKCklu\r\n            c3RhbmNlSWQYASABKAQSPwoFRW50cnkYAiABKAsyMC5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvUG9zdERhbm1ha3VFbnRyeSKWAQovQmF0dGxl\r\n            UmVwb3J0V2FsbEJhdHRsZVJlY29yZExldmVsRGFubWFrdVBvc3RBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEhIKCkluc3RhbmNlSWQYAiABKAQSPwoFRW50cnkYAyAB\r\n            KAsyMC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvUG9zdERhbm1h\r\n            a3VFbnRyeWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(GetBattleReportWallInfoReq), GetBattleReportWallInfoReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetBattleReportWallInfoAck), GetBattleReportWallInfoAck.Parser, new string[3] { "Result", "DailyInfos", "WeeklyInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetBattleReportWallBattleRecordReq), GetBattleReportWallBattleRecordReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetBattleReportWallBattleRecordAck), GetBattleReportWallBattleRecordAck.Parser, new string[4] { "Result", "Record", "ReportInfo", "LevelDanmaku" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LikeBattleReportWallBattleRecordReq), LikeBattleReportWallBattleRecordReq.Parser, new string[2] { "InstanceId", "IsLike" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LikeBattleReportWallBattleRecordAck), LikeBattleReportWallBattleRecordAck.Parser, new string[3] { "Result", "InstanceId", "IsLike" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleReportWallBattleRecordLevelDanmakuPostReq), BattleReportWallBattleRecordLevelDanmakuPostReq.Parser, new string[2] { "InstanceId", "Entry" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleReportWallBattleRecordLevelDanmakuPostAck), BattleReportWallBattleRecordLevelDanmakuPostAck.Parser, new string[3] { "Result", "InstanceId", "Entry" }, null, null, null)
		}));
	}
}
