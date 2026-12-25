using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class JiuruTowerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static JiuruTowerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChBKaXVydVRvd2VyLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2waEkNvbW1vbkRlZmluZS5wcm90byJSChhKaXVydVRvd2VyQmF0dGxlU3Rh\r\n            cnRSZXESEQoJVG93ZXJUeXBlGAEgASgFEg8KB0xldmVsSWQYAiABKAUSEgoK\r\n            U3ViTGV2ZWxJZBgDIAEoBSKsAQoYSml1cnVUb3dlckJhdHRsZVN0YXJ0QWNr\r\n            Eg4KBlJlc3VsdBgBIAEoBRIRCglUb3dlclR5cGUYAiABKAUSDwoHTGV2ZWxJ\r\n            ZBgDIAEoBRISCgpTdWJMZXZlbElkGAQgASgFEkgKD0JhdHRsZUJlZ2luSW5m\r\n            bxgFIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0\r\n            bGVCZWdpbkluZm8i5QEKGUppdXJ1VG93ZXJCYXR0bGVGaW5pc2hSZXESEQoJ\r\n            VG93ZXJUeXBlGAEgASgFEg8KB0xldmVsSWQYAiABKAUSEgoKU3ViTGV2ZWxJ\r\n            ZBgDIAEoBRJCCgxCYXR0bGVSZXBvcnQYBCABKAsyLC5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlUmVjb3JkEkwKDlN0YXRpc3RpY3NJ\r\n            bmZvGAUgASgLMjQuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            dHRsZVN0YXRpc3RpY3NJbmZvItEBChlKaXVydVRvd2VyQmF0dGxlRmluaXNo\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIRCglUb3dlclR5cGUYAiABKAUSDwoHTGV2\r\n            ZWxJZBgDIAEoBRISCgpTdWJMZXZlbElkGAQgASgFEg0KBUlzV2luGAUgASgI\r\n            EhYKDkFjaGlldmVtZW50SWRzGAYgAygFEkUKEENvbXBsZXRlZFJld2FyZHMY\r\n            ByADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRl\r\n            bUluZm8iOQojSml1cnVUb3dlclJlc2V0U3ViTGV2ZWxGb3JtYXRpb25SZXES\r\n            EgoKU3ViTGV2ZWxJZBgBIAEoBSJJCiNKaXVydVRvd2VyUmVzZXRTdWJMZXZl\r\n            bEZvcm1hdGlvbkFjaxIOCgZSZXN1bHQYASABKAUSEgoKU3ViTGV2ZWxJZBgC\r\n            IAEoBSI8ChJKaXVydVRvd2VyU3dlZXBSZXESEQoJVG93ZXJUeXBlGAEgASgF\r\n            EhMKC01hdGVyaWFsSWR4GAIgASgFIpMBChJKaXVydVRvd2VyU3dlZXBBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEhEKCVRvd2VyVHlwZRgCIAEoBRITCgtNYXRlcmlh\r\n            bElkeBgDIAEoBRJFChBDb21wbGV0ZWRSZXdhcmRzGAQgAygLMisuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(JiuruTowerBattleStartReq), JiuruTowerBattleStartReq.Parser, new string[3] { "TowerType", "LevelId", "SubLevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerBattleStartAck), JiuruTowerBattleStartAck.Parser, new string[5] { "Result", "TowerType", "LevelId", "SubLevelId", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerBattleFinishReq), JiuruTowerBattleFinishReq.Parser, new string[5] { "TowerType", "LevelId", "SubLevelId", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerBattleFinishAck), JiuruTowerBattleFinishAck.Parser, new string[7] { "Result", "TowerType", "LevelId", "SubLevelId", "IsWin", "AchievementIds", "CompletedRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerResetSubLevelFormationReq), JiuruTowerResetSubLevelFormationReq.Parser, new string[1] { "SubLevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerResetSubLevelFormationAck), JiuruTowerResetSubLevelFormationAck.Parser, new string[2] { "Result", "SubLevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerSweepReq), JiuruTowerSweepReq.Parser, new string[2] { "TowerType", "MaterialIdx" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuruTowerSweepAck), JiuruTowerSweepAck.Parser, new string[4] { "Result", "TowerType", "MaterialIdx", "CompletedRewards" }, null, null, null)
		}));
	}
}
