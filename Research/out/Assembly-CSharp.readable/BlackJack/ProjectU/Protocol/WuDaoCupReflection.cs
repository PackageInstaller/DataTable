using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class WuDaoCupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static WuDaoCupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5XdURhb0N1cC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iQQoVUHJvV3VEYW9DdXBSZXdhcmRTbG90\r\n            EhIKCkRpZmZpY3VsdHkYASABKAUSFAoMUHJvc3Blcml0eUlkGAIgASgFIlgK\r\n            G1d1RGFvQ3VwU2VsZWN0RGlmZmljdWx0eVJlcRIPCgdFbnRyeUlkGAEgASgF\r\n            EhIKCkRpZmZpY3VsdHkYAiABKAUSFAoMQ29uZmlybVJlc2V0GAMgASgIIlIK\r\n            G1d1RGFvQ3VwU2VsZWN0RGlmZmljdWx0eUFjaxIOCgZSZXN1bHQYASABKAUS\r\n            DwoHRW50cnlJZBgCIAEoBRISCgpEaWZmaWN1bHR5GAMgASgFIjoKFld1RGFv\r\n            Q3VwQmF0dGxlU3RhcnRSZXESDwoHRW50cnlJZBgBIAEoBRIPCgdMZXZlbElk\r\n            GAIgASgFIo4BChZXdURhb0N1cEJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgB\r\n            IAEoBRIPCgdFbnRyeUlkGAIgASgFEg8KB0xldmVsSWQYAyABKAUSQgoJQmVn\r\n            aW5JbmZvGAQgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlBy\r\n            b0JhdHRsZUJlZ2luSW5mbyLHAQoXV3VEYW9DdXBCYXR0bGVGaW5pc2hSZXES\r\n            DwoHRW50cnlJZBgBIAEoBRIPCgdMZXZlbElkGAIgASgFEjwKBlJlY29yZBgD\r\n            IAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVS\r\n            ZWNvcmQSTAoOU3RhdGlzdGljc0luZm8YBCABKAsyNC5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlU3RhdGlzdGljc0luZm8iigMKF1d1\r\n            RGFvQ3VwQmF0dGxlRmluaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdFbnRy\r\n            eUlkGAIgASgFEg8KB0xldmVsSWQYAyABKAUSPAoHUmV3YXJkcxgEIAMoCzIr\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJH\r\n            CgtSZXdhcmRTbG90cxgFIAMoCzIyLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9XdURhb0N1cFJld2FyZFNsb3QSGgoSTmV3UHJvc3Blcml0eUxl\r\n            dmVsGAYgASgFEhkKEUNoYWxsZW5nZVVubG9ja2VkGAcgASgIEhYKDkZpbmlz\r\n            aGVkTGV2ZWxzGAggAygFEh4KFkNvbXBsZXRlQWNoaWV2ZW1lbnRJZHMYCSAD\r\n            KAUSRwoSQWNoaWV2ZW1lbnRSZXdhcmRzGAogAygLMisuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvIjQKEFd1RGFvQ3VwU3dl\r\n            ZXBSZXESDwoHRW50cnlJZBgBIAEoBRIPCgdMZXZlbElkGAIgASgFIuMBChBX\r\n            dURhb0N1cFN3ZWVwQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdFbnRyeUlkGAIg\r\n            ASgFEg8KB0xldmVsSWQYAyABKAUSPAoHUmV3YXJkcxgEIAMoCzIrLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJHCgtSZXdh\r\n            cmRTbG90cxgFIAMoCzIyLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Q\r\n            cm9XdURhb0N1cFJld2FyZFNsb3QSFgoORmluaXNoZWRMZXZlbHMYBiADKAUi\r\n            IwoQV3VEYW9DdXBSZXNldFJlcRIPCgdFbnRyeUlkGAEgASgFIjMKEFd1RGFv\r\n            Q3VwUmVzZXRBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0VudHJ5SWQYAiABKAUi\r\n            SQoWV3VEYW9DdXBTZXRDaGFtcGlvblJlcRIPCgdFbnRyeUlkGAEgASgFEg4K\r\n            BlNlY3RJZBgCIAEoBRIOCgZDaGFySWQYAyABKAUiWQoWV3VEYW9DdXBTZXRD\r\n            aGFtcGlvbkFjaxIOCgZSZXN1bHQYASABKAUSDwoHRW50cnlJZBgCIAEoBRIO\r\n            CgZTZWN0SWQYAyABKAUSDgoGQ2hhcklkGAQgASgFYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(ProWuDaoCupRewardSlot), ProWuDaoCupRewardSlot.Parser, new string[2] { "Difficulty", "ProsperityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSelectDifficultyReq), WuDaoCupSelectDifficultyReq.Parser, new string[3] { "EntryId", "Difficulty", "ConfirmReset" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSelectDifficultyAck), WuDaoCupSelectDifficultyAck.Parser, new string[3] { "Result", "EntryId", "Difficulty" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupBattleStartReq), WuDaoCupBattleStartReq.Parser, new string[2] { "EntryId", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupBattleStartAck), WuDaoCupBattleStartAck.Parser, new string[4] { "Result", "EntryId", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupBattleFinishReq), WuDaoCupBattleFinishReq.Parser, new string[4] { "EntryId", "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupBattleFinishAck), WuDaoCupBattleFinishAck.Parser, new string[10] { "Result", "EntryId", "LevelId", "Rewards", "RewardSlots", "NewProsperityLevel", "ChallengeUnlocked", "FinishedLevels", "CompleteAchievementIds", "AchievementRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSweepReq), WuDaoCupSweepReq.Parser, new string[2] { "EntryId", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSweepAck), WuDaoCupSweepAck.Parser, new string[6] { "Result", "EntryId", "LevelId", "Rewards", "RewardSlots", "FinishedLevels" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupResetReq), WuDaoCupResetReq.Parser, new string[1] { "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupResetAck), WuDaoCupResetAck.Parser, new string[2] { "Result", "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSetChampionReq), WuDaoCupSetChampionReq.Parser, new string[3] { "EntryId", "SectId", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WuDaoCupSetChampionAck), WuDaoCupSetChampionAck.Parser, new string[4] { "Result", "EntryId", "SectId", "CharId" }, null, null, null)
		}));
	}
}
