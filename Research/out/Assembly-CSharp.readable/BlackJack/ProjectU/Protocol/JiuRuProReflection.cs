using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class JiuRuProReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static JiuRuProReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5KaXVSdVByby5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iTQoWSml1UnVQcm9CYXR0bGVTdGFydFJl\r\n            cRISCgpBY3Rpdml0eUlkGAIgASgFEg0KBUxldmVsGAMgASgFEhAKCEFmZml4\r\n            SWRzGAQgAygFIrgBChZKaXVSdVByb0JhdHRsZVN0YXJ0QWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRISCgpBY3Rpdml0eUlkGAIgASgFEg0KBUxldmVsGAMgASgFEhAK\r\n            CEFmZml4SWRzGAQgAygFEkIKCUJlZ2luSW5mbxgFIAEoCzIvLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8SFQoNQmF0\r\n            dGxlU2NlbmVJZBgGIAEoBSLOAQoXSml1UnVQcm9CYXR0bGVGaW5pc2hSZXES\r\n            EgoKQWN0aXZpdHlJZBgCIAEoBRINCgVMZXZlbBgDIAEoBRJCCgxCYXR0bGVS\r\n            ZXBvcnQYBCABKAsyLC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmF0dGxlUmVjb3JkEkwKDlN0YXRpc3RpY3NJbmZvGAUgASgLMjQuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVN0YXRpc3RpY3NJbmZv\r\n            InEKF0ppdVJ1UHJvQmF0dGxlRmluaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRIS\r\n            CgpBY3Rpdml0eUlkGAIgASgFEg0KBUxldmVsGAMgASgFEhEKCVR1cm5Sb3Vu\r\n            ZBgEIAEoBRIQCghEaWVkQ2hhchgFIAEoBSI+ChtKaXVSdVByb0JhdHRsZVJl\r\n            Y29yZEluZm9SZXESDgoGVXNlcklkGAIgASgJEg8KB0VudHJ5SWQYAyABKAUi\r\n            kQEKG0ppdVJ1UHJvQmF0dGxlUmVjb3JkSW5mb0FjaxIOCgZSZXN1bHQYASAB\r\n            KAUSDgoGVXNlcklkGAIgASgJElIKDUNvbXBsZXRlZEluZm8YAyABKAsyOy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvSml1UnVQcm9CYXR0bGVD\r\n            b21wbGV0ZWRJbmZvIt0BChRQcm9KaXVSdVByb0VudHJ5SW5mbxIWCg5TZWxl\r\n            Y3RBZmZpeElkcxgCIAMoBRIPCgdFbnRyeUlkGAMgASgFEhAKCFRvcExldmVs\r\n            GAQgASgFEhgKEEJhdHRsZUhlaWdoTGV2ZWwYBSABKAUSHQoVQmF0dGxlSGVp\r\n            Z2hMZXZlbFJvdW5kGAYgASgFEhYKDlRvdGFsQmF0dGxlTnVtGAcgASgFEhUK\r\n            DUdldFJhbmtSZXdhcmQYCCABKAgSEQoJU3RhcnRUaW1lGAkgASgDEg8KB0Vu\r\n            ZFRpbWUYCiABKAMidAoeUHJvSml1UnVQcm9CYXR0bGVDb21wbGV0ZWRJbmZv\r\n            EkEKCUNoYXJJbmZvcxgBIAMoCzIuLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9DaGFyU2ltcGxlSW5mbxIPCgdFbnRyeUlkGAIgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleStartReq), JiuRuProBattleStartReq.Parser, new string[3] { "ActivityId", "Level", "AffixIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleStartAck), JiuRuProBattleStartAck.Parser, new string[6] { "Result", "ActivityId", "Level", "AffixIds", "BeginInfo", "BattleSceneId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleFinishReq), JiuRuProBattleFinishReq.Parser, new string[4] { "ActivityId", "Level", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleFinishAck), JiuRuProBattleFinishAck.Parser, new string[5] { "Result", "ActivityId", "Level", "TurnRound", "DiedChar" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleRecordInfoReq), JiuRuProBattleRecordInfoReq.Parser, new string[2] { "UserId", "EntryId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JiuRuProBattleRecordInfoAck), JiuRuProBattleRecordInfoAck.Parser, new string[3] { "Result", "UserId", "CompletedInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProJiuRuProEntryInfo), ProJiuRuProEntryInfo.Parser, new string[9] { "SelectAffixIds", "EntryId", "TopLevel", "BattleHeighLevel", "BattleHeighLevelRound", "TotalBattleNum", "GetRankReward", "StartTime", "EndTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProJiuRuProBattleCompletedInfo), ProJiuRuProBattleCompletedInfo.Parser, new string[2] { "CharInfos", "EntryId" }, null, null, null)
		}));
	}
}
