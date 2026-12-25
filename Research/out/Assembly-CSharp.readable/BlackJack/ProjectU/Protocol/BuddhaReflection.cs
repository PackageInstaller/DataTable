using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BuddhaReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BuddhaReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgxCdWRkaGEucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbBoS\r\n            Q29tbW9uRGVmaW5lLnByb3RvIlMKFEJ1ZGRoYUJhdHRsZVN0YXJ0UmVxEg8K\r\n            B0xldmVsSWQYASABKAUSEwoLT3VyQWZmaXhJZHMYAiADKAUSFQoNRW5lbXlB\r\n            ZmZpeElkcxgDIAMoBSKnAQoUQnVkZGhhQmF0dGxlU3RhcnRBY2sSDgoGUmVz\r\n            dWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSEwoLT3VyQWZmaXhJZHMYAyAD\r\n            KAUSFQoNRW5lbXlBZmZpeElkcxgEIAMoBRJCCglCZWdpbkluZm8YBSABKAsy\r\n            Ly5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlQmVnaW5J\r\n            bmZvIrQBChVCdWRkaGFCYXR0bGVGaW5pc2hSZXESDwoHTGV2ZWxJZBgBIAEo\r\n            BRI8CgZSZWNvcmQYAiABKAsyLC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2wuUHJvQmF0dGxlUmVjb3JkEkwKDlN0YXRpc3RpY3NJbmZvGAMgASgLMjQu\r\n            QmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVN0YXRpc3Rp\r\n            Y3NJbmZvItgCChVCdWRkaGFCYXR0bGVGaW5pc2hBY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEg8KB0xldmVsSWQYAiABKAUSQAoLRHJvcFJld2FyZHMYAyADKAsyKy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SRwoS\r\n            QWNoaWV2ZW1lbnRSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkQKD1RyZWFzdXJlUmV3YXJkcxgF\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbxJNChhIaWdoZXN0RGlmZmljdWx0eVJld2FyZHMYBiADKAsyKy5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8iNgoRQnVk\r\n            ZGhhQnV5QWZmaXhSZXESEAoIQnVkZGhhSWQYASABKAUSDwoHQWZmaXhJZBgC\r\n            IAEoBSJGChFCdWRkaGFCdXlBZmZpeEFjaxIOCgZSZXN1bHQYASABKAUSEAoI\r\n            QnVkZGhhSWQYAiABKAUSDwoHQWZmaXhJZBgDIAEoBSIqChdCdWRkaGFRdWlj\r\n            a0NoYWxsZW5nZVJlcRIPCgdMZXZlbElkGAEgASgFIssBChdCdWRkaGFRdWlj\r\n            a0NoYWxsZW5nZUFjaxIOCgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEo\r\n            BRJGChFEaWZmaWN1bHR5UmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJHChJBY2hpZXZlbWVudFJl\r\n            d2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmFnSXRlbUluZm8ijAEKElByb0J1ZGRoYUxldmVsSW5mbxIKCgJJZBgBIAEo\r\n            BRIZChFIaWdoZXN0RGlmZmljdWx0eRgCIAEoBRIeChZDdXJTZWxlY3RlZE91\r\n            ckFmZml4SWRzGAMgAygFEiAKGEN1clNlbGVjdGVkRW5lbXlBZmZpeElkcxgE\r\n            IAMoBRINCgVTY29yZRgFIAEoBSJqChdQcm9CdWRkaGFMZXZlbEdyb3VwSW5m\r\n            bxIKCgJJZBgBIAEoBRJDCgpMZXZlbEluZm9zGAIgAygLMi8uQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb0J1ZGRoYUxldmVsSW5mbyLQAQoRUHJv\r\n            QnVkZGhhVW5pdEluZm8SCgoCSWQYASABKAUSFwoPTmV4dFJlZnJlc2hUaW1l\r\n            GAIgASgDEhkKEVRvZGF5RGFpbHlMZXZlbElkGAMgASgFEhQKDFN1cHBvcnRQ\r\n            b2ludBgEIAEoBRIWCg5Cb3VnaHRBZmZpeElkcxgFIAMoBRJNCg9MZXZlbEdy\r\n            b3VwSW5mb3MYBiADKAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wu\r\n            UHJvQnVkZGhhTGV2ZWxHcm91cEluZm8icgoUUHJvQnVkZGhhSGlnaGVzdElu\r\n            Zm8SDAoEVHlwZRgBIAEoBRISCgpEaWZmaWN1bHR5GAIgASgFEiAKGEJhdHRs\r\n            ZUFjaGlldmVtZW50SW5kZXhlcxgDIAMoBRIWCg5NaXNzaW9uSW5kZXhlcxgE\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(BuddhaBattleStartReq), BuddhaBattleStartReq.Parser, new string[3] { "LevelId", "OurAffixIds", "EnemyAffixIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaBattleStartAck), BuddhaBattleStartAck.Parser, new string[5] { "Result", "LevelId", "OurAffixIds", "EnemyAffixIds", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaBattleFinishReq), BuddhaBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaBattleFinishAck), BuddhaBattleFinishAck.Parser, new string[6] { "Result", "LevelId", "DropRewards", "AchievementRewards", "TreasureRewards", "HighestDifficultyRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaBuyAffixReq), BuddhaBuyAffixReq.Parser, new string[2] { "BuddhaId", "AffixId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaBuyAffixAck), BuddhaBuyAffixAck.Parser, new string[3] { "Result", "BuddhaId", "AffixId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaQuickChallengeReq), BuddhaQuickChallengeReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuddhaQuickChallengeAck), BuddhaQuickChallengeAck.Parser, new string[4] { "Result", "LevelId", "DifficultyRewards", "AchievementRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBuddhaLevelInfo), ProBuddhaLevelInfo.Parser, new string[5] { "Id", "HighestDifficulty", "CurSelectedOurAffixIds", "CurSelectedEnemyAffixIds", "Score" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBuddhaLevelGroupInfo), ProBuddhaLevelGroupInfo.Parser, new string[2] { "Id", "LevelInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBuddhaUnitInfo), ProBuddhaUnitInfo.Parser, new string[6] { "Id", "NextRefreshTime", "TodayDailyLevelId", "SupportPoint", "BoughtAffixIds", "LevelGroupInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBuddhaHighestInfo), ProBuddhaHighestInfo.Parser, new string[4] { "Type", "Difficulty", "BattleAchievementIndexes", "MissionIndexes" }, null, null, null)
		}));
	}
}
