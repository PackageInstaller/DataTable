using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class MissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg1NaXNzaW9uLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wa\r\n            EkNvbW1vbkRlZmluZS5wcm90byI1ChpNaXNzaW9uQ29tcGxldGVkQ29uZmly\r\n            bVJlcRIXCg9NaXNzaW9uQ29uZmlnSWQYASABKAUizAEKGk1pc3Npb25Db21w\r\n            bGV0ZWRDb25maXJtQWNrEg4KBlJlc3VsdBgBIAEoBRIXCg9NaXNzaW9uQ29u\r\n            ZmlnSWQYAiABKAUSPAoHUmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJHChJOb3ZpY2VTcGVlZFJl\r\n            d2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QmFnSXRlbUluZm8iNAodTWlzc2lvbkNvbXBsZXRlZEFsbENvbmZpcm1SZXES\r\n            EwoLTWlzc2lvblR5cGUYASABKAUi4AEKHU1pc3Npb25Db21wbGV0ZWRBbGxD\r\n            b25maXJtQWNrEg4KBlJlc3VsdBgBIAEoBRITCgtNaXNzaW9uVHlwZRgCIAEo\r\n            BRI8CgdSZXdhcmRzGAMgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0JhZ0l0ZW1JbmZvEhMKC01pc3Npb25MaXN0GAQgAygFEkcKEk5v\r\n            dmljZVNwZWVkUmV3YXJkcxgFIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYWdJdGVtSW5mbyJzChpNaXNzaW9uQ29tcGxldGVkQ29u\r\n            ZmlybU50ZhIXCg9NaXNzaW9uQ29uZmlnSWQYAiABKAUSPAoHUmV3YXJkcxgD\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbyI5Ch5NaXNzaW9uQ29tcGxldGVkV2FpdENvbmZpcm1OdGYSFwoPTWlz\r\n            c2lvbkNvbmZpZ0lkGAEgASgFImgKJE1pc3Npb25Db21wbGV0ZUNvbmRQcm9n\r\n            cmVzc1VwZGF0ZU50ZhIXCg9NaXNzaW9uQ29uZmlnSWQYASABKAUSEQoJQ29u\r\n            ZEluZGV4GAIgASgFEhQKDENvbmRQcm9ncmVzcxgDIAEoBSIpCg5NaXNzaW9u\r\n            RmFpbE50ZhIXCg9NaXNzaW9uQ29uZmlnSWQYASABKAUiXAoSTWlzc2lvbkFj\r\n            Y2VwdGVkTnRmEkYKB21pc3Npb24YASABKAsyNS5CbGFja0phY2suUHJvamVj\r\n            dFUuUHJvdG9jb2wuUHJvUHJvY2Vzc2luZ01pc3Npb25JbmZvIhcKFURhaWx5\r\n            TWlzc2lvblJlbW92ZU50ZiJBCh1Ob3ZpY2VNaXNzaW9uUmVjZWl2ZVJld2Fy\r\n            ZFJlcRIPCgdHcm91cElkGAEgASgFEg8KB1N0YWdlSWQYAiABKAUijwEKHU5v\r\n            dmljZU1pc3Npb25SZWNlaXZlUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRIP\r\n            CgdHcm91cElkGAQgASgFEg8KB1N0YWdlSWQYAiABKAUSPAoHUmV3YXJkcxgD\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbyJECiJOb3ZpY2VNaXNzaW9uUmVjZWl2ZUV4dHJhUmV3YXJkUmVxEg8K\r\n            B0dyb3VwSWQYASABKAUSDQoFUG9pbnQYAiABKAUikgEKIk5vdmljZU1pc3Np\r\n            b25SZWNlaXZlRXh0cmFSZXdhcmRBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0dy\r\n            b3VwSWQYBCABKAUSDQoFUG9pbnQYAiABKAUSPAoHUmV3YXJkcxgDIAMoCzIr\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyJb\r\n            ChdHbG9iYWxNaXNzaW9uUmVmcmVzaE50ZhJACgVJbmZvcxgBIAMoCzIxLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9HbG9iYWxNaXNzaW9uSW5m\r\n            byJECiNOb3ZpY2VMZXZlbE1pc3Npb25HZXRTY29yZVJld2FyZFJlcRINCgVT\r\n            Y29yZRgBIAEoBRIOCgZJc0ZyZWUYAiABKAgikgEKI05vdmljZUxldmVsTWlz\r\n            c2lvbkdldFNjb3JlUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRINCgVTY29y\r\n            ZRgCIAEoBRIOCgZJc0ZyZWUYAyABKAgSPAoHUmV3YXJkcxgEIAMoCzIrLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyIuCh1E\r\n            YWlseU1pc3Npb25HZXRTY29yZVJld2FyZFJlcRINCgVTY29yZRgBIAMoBSJ8\r\n            Ch1EYWlseU1pc3Npb25HZXRTY29yZVJld2FyZEFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSDQoFU2NvcmUYAiADKAUSPAoHUmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[19]
		{
			new GeneratedClrTypeInfo(typeof(MissionCompletedConfirmReq), MissionCompletedConfirmReq.Parser, new string[1] { "MissionConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompletedConfirmAck), MissionCompletedConfirmAck.Parser, new string[4] { "Result", "MissionConfigId", "Rewards", "NoviceSpeedRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompletedAllConfirmReq), MissionCompletedAllConfirmReq.Parser, new string[1] { "MissionType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompletedAllConfirmAck), MissionCompletedAllConfirmAck.Parser, new string[5] { "Result", "MissionType", "Rewards", "MissionList", "NoviceSpeedRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompletedConfirmNtf), MissionCompletedConfirmNtf.Parser, new string[2] { "MissionConfigId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompletedWaitConfirmNtf), MissionCompletedWaitConfirmNtf.Parser, new string[1] { "MissionConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionCompleteCondProgressUpdateNtf), MissionCompleteCondProgressUpdateNtf.Parser, new string[3] { "MissionConfigId", "CondIndex", "CondProgress" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionFailNtf), MissionFailNtf.Parser, new string[1] { "MissionConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionAcceptedNtf), MissionAcceptedNtf.Parser, new string[1] { "mission" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DailyMissionRemoveNtf), DailyMissionRemoveNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceMissionReceiveRewardReq), NoviceMissionReceiveRewardReq.Parser, new string[2] { "GroupId", "StageId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceMissionReceiveRewardAck), NoviceMissionReceiveRewardAck.Parser, new string[4] { "Result", "GroupId", "StageId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceMissionReceiveExtraRewardReq), NoviceMissionReceiveExtraRewardReq.Parser, new string[2] { "GroupId", "Point" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceMissionReceiveExtraRewardAck), NoviceMissionReceiveExtraRewardAck.Parser, new string[4] { "Result", "GroupId", "Point", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GlobalMissionRefreshNtf), GlobalMissionRefreshNtf.Parser, new string[1] { "Infos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceLevelMissionGetScoreRewardReq), NoviceLevelMissionGetScoreRewardReq.Parser, new string[2] { "Score", "IsFree" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(NoviceLevelMissionGetScoreRewardAck), NoviceLevelMissionGetScoreRewardAck.Parser, new string[4] { "Result", "Score", "IsFree", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DailyMissionGetScoreRewardReq), DailyMissionGetScoreRewardReq.Parser, new string[1] { "Score" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DailyMissionGetScoreRewardAck), DailyMissionGetScoreRewardAck.Parser, new string[3] { "Result", "Score", "Rewards" }, null, null, null)
		}));
	}
}
