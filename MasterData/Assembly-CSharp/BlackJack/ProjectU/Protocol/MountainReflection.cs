using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class MountainReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MountainReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5Nb3VudGFpbi5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iQwoTTW91bnRhaW5HZXROb2Rlc1JlcRIY\r\n            ChBTZWxlY3REaWZmaWN1bHR5GAEgASgIEhIKCk1vdW50YWluSWQYAiABKAUi\r\n            4gEKE01vdW50YWluR2V0Tm9kZXNBY2sSDgoGUmVzdWx0GAEgASgFEhIKCk1v\r\n            dW50YWluSWQYAiABKAUSFwoPTmV4dFJlZnJlc2hUaW1lGAMgASgDEkcKB0Jh\r\n            dHRsZXMYBCADKAsyNi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            TW91bnRhaW5CYXR0bGVOb2RlSW5mbxJFCgZFdmVudHMYBSADKAsyNS5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvTW91bnRhaW5FdmVudE5vZGVJ\r\n            bmZvIiMKEk1vdW50YWluU2hvcEJ1eVJlcRINCgVJbmRleBgBIAEoBSJxChJN\r\n            b3VudGFpblNob3BCdXlBY2sSDgoGUmVzdWx0GAEgASgFEg0KBUluZGV4GAIg\r\n            ASgFEjwKB1Jld2FyZHMYAyADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQmFnSXRlbUluZm8iIQoPTW91bnRhaW5QcmF5UmVxEg4KBkNo\r\n            YXJJZBgBIAEoBSIxCg9Nb3VudGFpblByYXlBY2sSDgoGUmVzdWx0GAEgASgF\r\n            Eg4KBkNoYXJJZBgCIAEoBSIUChJNb3VudGFpbkxvdHRlcnlSZXEiYgoSTW91\r\n            bnRhaW5Mb3R0ZXJ5QWNrEg4KBlJlc3VsdBgBIAEoBRI8CgdSZXdhcmRzGAIg\r\n            AygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1J\r\n            bmZvIi0KFk1vdW50YWluRGlhbG9nRXZlbnRSZXESEwoLU2VsZWN0SW5kZXgY\r\n            ASABKAUiewoWTW91bnRhaW5EaWFsb2dFdmVudEFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSEwoLU2VsZWN0SW5kZXgYAiABKAUSPAoHUmV3YXJkcxgDIAMoCzIrLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyI0Ch1N\r\n            b3VudGFpbkJhdHRsZUJlZm9yZVNlbGVjdFJlcRITCgtTZWxlY3RJbmRleBgB\r\n            IAEoBSKRAQodTW91bnRhaW5CYXR0bGVCZWZvcmVTZWxlY3RBY2sSDgoGUmVz\r\n            dWx0GAEgASgFEhMKC1NlbGVjdEluZGV4GAIgASgFEg0KBUFuZ3J5GAMgASgI\r\n            EjwKB1Jld2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2wuUHJvQmFnSXRlbUluZm8iLwoWTW91bnRhaW5CYXR0bGVTdGFydFJlcRIV\r\n            Cg1Vc2VBcnRpZmFjdElkGAEgASgFIoMBChZNb3VudGFpbkJhdHRsZVN0YXJ0\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIVCg1Vc2VBcnRpZmFjdElkGAIgASgFEkIK\r\n            CUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9CYXR0bGVCZWdpbkluZm8iqwEKF01vdW50YWluQmF0dGxlRmluaXNo\r\n            UmVxEkIKDEJhdHRsZVJlY29yZBgBIAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0luZm8Y\r\n            AiABKAsyNC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxl\r\n            U3RhdGlzdGljc0luZm8ivAEKF01vdW50YWluQmF0dGxlRmluaXNoQWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRINCgVJc1dpbhgCIAEoCBI8CgdSZXdhcmRzGAMgAygL\r\n            MisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZv\r\n            EkQKD0V4Y2hhbmdlUmV3YXJkcxgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyIcChpNb3VudGFpbkV2ZW50Tm9k\r\n            ZUZpbmlzaFJlcSIsChpNb3VudGFpbkV2ZW50Tm9kZUZpbmlzaEFjaxIOCgZS\r\n            ZXN1bHQYASABKAUiNgofTW91bnRhaW5FdmVudE5vZGVTZWxlY3RJbmRleFJl\r\n            cRITCgtTZWxlY3RJbmRleBgBIAEoBSJGCh9Nb3VudGFpbkV2ZW50Tm9kZVNl\r\n            bGVjdEluZGV4QWNrEg4KBlJlc3VsdBgBIAEoBRITCgtTZWxlY3RJbmRleBgC\r\n            IAEoBSISChBNb3VudGFpblN3ZWVwUmVxInQKEE1vdW50YWluU3dlZXBBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEhIKCkNvc3RFbmVyZ3kYAiABKAUSPAoHUmV3YXJk\r\n            cxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJ\r\n            dGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[22]
		{
			new GeneratedClrTypeInfo(typeof(MountainGetNodesReq), MountainGetNodesReq.Parser, new string[2] { "SelectDifficulty", "MountainId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainGetNodesAck), MountainGetNodesAck.Parser, new string[5] { "Result", "MountainId", "NextRefreshTime", "Battles", "Events" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainShopBuyReq), MountainShopBuyReq.Parser, new string[1] { "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainShopBuyAck), MountainShopBuyAck.Parser, new string[3] { "Result", "Index", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainPrayReq), MountainPrayReq.Parser, new string[1] { "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainPrayAck), MountainPrayAck.Parser, new string[2] { "Result", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainLotteryReq), MountainLotteryReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainLotteryAck), MountainLotteryAck.Parser, new string[2] { "Result", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainDialogEventReq), MountainDialogEventReq.Parser, new string[1] { "SelectIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainDialogEventAck), MountainDialogEventAck.Parser, new string[3] { "Result", "SelectIndex", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleBeforeSelectReq), MountainBattleBeforeSelectReq.Parser, new string[1] { "SelectIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleBeforeSelectAck), MountainBattleBeforeSelectAck.Parser, new string[4] { "Result", "SelectIndex", "Angry", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleStartReq), MountainBattleStartReq.Parser, new string[1] { "UseArtifactId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleStartAck), MountainBattleStartAck.Parser, new string[3] { "Result", "UseArtifactId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleFinishReq), MountainBattleFinishReq.Parser, new string[2] { "BattleRecord", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainBattleFinishAck), MountainBattleFinishAck.Parser, new string[4] { "Result", "IsWin", "Rewards", "ExchangeRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainEventNodeFinishReq), MountainEventNodeFinishReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainEventNodeFinishAck), MountainEventNodeFinishAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainEventNodeSelectIndexReq), MountainEventNodeSelectIndexReq.Parser, new string[1] { "SelectIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainEventNodeSelectIndexAck), MountainEventNodeSelectIndexAck.Parser, new string[2] { "Result", "SelectIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainSweepReq), MountainSweepReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MountainSweepAck), MountainSweepAck.Parser, new string[3] { "Result", "CostEnergy", "Rewards" }, null, null, null)
		}));
	}
}
