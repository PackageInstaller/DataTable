using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class DelegateMissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DelegateMissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVEZWxlZ2F0ZU1pc3Npb24ucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIlEKGEFjY2VwdERlbGVnYXRl\r\n            TWlzc2lvblJlcRIKCgJJZBgBIAEoBRISCgpDaGFyYWN0ZXJzGAIgAygFEhUK\r\n            DUlzU2hhcmVkR3VpbGQYAyABKAgingIKGEFjY2VwdERlbGVnYXRlTWlzc2lv\r\n            bkFjaxIOCgZSZXN1bHQYASABKAUSSwoESW5mbxgCIAEoCzI9LkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9Qcm9jZXNzaW5nRGVsZWdhdGVNaXNz\r\n            aW9uSW5mbxJUCgpBc3Npc3RJbmZvGAMgASgLMkAuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb1dhaXRDb29wZXJhdGVEZWxlZ2F0ZU1pc3Npb25J\r\n            bmZvEk8KC1BlbmRpbmdJbmZvGAQgASgLMjouQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb1BlbmRpbmdEZWxlZ2F0ZU1pc3Npb25JbmZvIiwKGENh\r\n            bmNlbERlbGVnYXRlTWlzc2lvblJlcRIQCghDb25maWdJZBgBIAEoBSI8ChhD\r\n            YW5jZWxEZWxlZ2F0ZU1pc3Npb25BY2sSDgoGUmVzdWx0GAEgASgFEhAKCENv\r\n            bmZpZ0lkGAIgASgFIjgKJEdldENvbXBsZXRlZERlbGVnYXRlTWlzc2lvblJl\r\n            d2FyZFJlcRIQCghDb25maWdJZBgBIAEoBSLJAQokR2V0Q29tcGxldGVkRGVs\r\n            ZWdhdGVNaXNzaW9uUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRIQCghDb25m\r\n            aWdJZBgCIAEoBRI8CgdSZXdhcmRzGAMgAygLMisuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkEKDEJvbnVzUmV3YXJkcxgE\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mbyIyChxEZWxlZ2F0ZU1pc3Npb25TbG90VXBkYXRlTnRmEhIKClNsb3RO\r\n            dW1iZXIYASABKAUiLAoeQWRkTmV3VW5sb2NrRGVsZWdhdGVNaXNzaW9uTnRm\r\n            EgoKAmlkGAEgASgFIjkKJVByb2Nlc3NpbmdEZWxlZ2F0ZU1pc3Npb25Db21w\r\n            bGV0ZWROdGYSEAoIQ29uZmlnSWQYASABKAUiTgopUHJvY2Vzc2luZ0RlbGVn\r\n            YXRlTWlzc2lvbkVuZFRpbWVVcGRhdGVOdGYSEAoIQ29uZmlnSWQYASABKAUS\r\n            DwoHRW5kVGltZRgCIAEoAyKGAQojQ29vcGVyYXRlRGVsZWdhdGVNaXNzaW9u\r\n            QXNzaXN0ZWROdGYSSwoESW5mbxgBIAEoCzI9LkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9Qcm9jZXNzaW5nRGVsZWdhdGVNaXNzaW9uSW5mbxIS\r\n            CgpBc3Npc3RVc2VyGAIgASgJIlEKIFNoYXJlZERlbGVnYXRlTWlzc2lvbkFz\r\n            c2lzdGVkTnRmEhkKEURlbGVnYXRlTWlzc2lvbklkGAEgASgFEhIKCkFzc2lz\r\n            dFVzZXIYAiABKAkiPgohRGVsZWdhdGVNaXNzaW9uQnV5RGVjcmVhc2VUaW1l\r\n            UmVxEhkKEURlbGVnYXRlTWlzc2lvbklkGAEgASgFIk4KIURlbGVnYXRlTWlz\r\n            c2lvbkJ1eURlY3JlYXNlVGltZUFjaxIOCgZSZXN1bHQYASABKAUSGQoRRGVs\r\n            ZWdhdGVNaXNzaW9uSWQYAiABKAUiPAofUmVmcmVzaFNoYXJlZERlbGVnYXRl\r\n            TWlzc2lvblJlcRIZChFEZWxlZ2F0ZU1pc3Npb25JZBgBIAEoBSJeCh9SZWZy\r\n            ZXNoU2hhcmVkRGVsZWdhdGVNaXNzaW9uQWNrEg4KBlJlc3VsdBgBIAEoBRIZ\r\n            ChFEZWxlZ2F0ZU1pc3Npb25JZBgCIAEoBRIQCghHdWlsZFNlcRgDIAEoBCI/\r\n            CiJSZWZyZXNoQ29vcGVyYXRlRGVsZWdhdGVNaXNzaW9uUmVxEhkKEURlbGVn\r\n            YXRlTWlzc2lvbklkGAEgASgFImEKIlJlZnJlc2hDb29wZXJhdGVEZWxlZ2F0\r\n            ZU1pc3Npb25BY2sSDgoGUmVzdWx0GAEgASgFEhkKEURlbGVnYXRlTWlzc2lv\r\n            bklkGAIgASgFEhAKCEd1aWxkU2VxGAMgASgEIjEKIFVwUGVuZGluZ0RlbGVn\r\n            YXRlTWlzc2lvbkluZGV4UmVxEg0KBUluZGV4GAEgASgFIkEKIFVwUGVuZGlu\r\n            Z0RlbGVnYXRlTWlzc2lvbkluZGV4QWNrEg4KBlJlc3VsdBgBIAEoBRINCgVJ\r\n            bmRleBgCIAEoBSJQCh5VbmxvY2tSYW5kb21EZWxlZ2F0ZU1pc3Npb25OdGYS\r\n            GQoRRGVsZWdhdGVNaXNzaW9uSWQYASABKAUSEwoLQWRkT3JSZW1vdmUYAiAB\r\n            KAhiBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[21]
		{
			new GeneratedClrTypeInfo(typeof(AcceptDelegateMissionReq), AcceptDelegateMissionReq.Parser, new string[3] { "Id", "Characters", "IsSharedGuild" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AcceptDelegateMissionAck), AcceptDelegateMissionAck.Parser, new string[4] { "Result", "Info", "AssistInfo", "PendingInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CancelDelegateMissionReq), CancelDelegateMissionReq.Parser, new string[1] { "ConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CancelDelegateMissionAck), CancelDelegateMissionAck.Parser, new string[2] { "Result", "ConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetCompletedDelegateMissionRewardReq), GetCompletedDelegateMissionRewardReq.Parser, new string[1] { "ConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetCompletedDelegateMissionRewardAck), GetCompletedDelegateMissionRewardAck.Parser, new string[4] { "Result", "ConfigId", "Rewards", "BonusRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DelegateMissionSlotUpdateNtf), DelegateMissionSlotUpdateNtf.Parser, new string[1] { "SlotNumber" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AddNewUnlockDelegateMissionNtf), AddNewUnlockDelegateMissionNtf.Parser, new string[1] { "id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProcessingDelegateMissionCompletedNtf), ProcessingDelegateMissionCompletedNtf.Parser, new string[1] { "ConfigId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProcessingDelegateMissionEndTimeUpdateNtf), ProcessingDelegateMissionEndTimeUpdateNtf.Parser, new string[2] { "ConfigId", "EndTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CooperateDelegateMissionAssistedNtf), CooperateDelegateMissionAssistedNtf.Parser, new string[2] { "Info", "AssistUser" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SharedDelegateMissionAssistedNtf), SharedDelegateMissionAssistedNtf.Parser, new string[2] { "DelegateMissionId", "AssistUser" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DelegateMissionBuyDecreaseTimeReq), DelegateMissionBuyDecreaseTimeReq.Parser, new string[1] { "DelegateMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DelegateMissionBuyDecreaseTimeAck), DelegateMissionBuyDecreaseTimeAck.Parser, new string[2] { "Result", "DelegateMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RefreshSharedDelegateMissionReq), RefreshSharedDelegateMissionReq.Parser, new string[1] { "DelegateMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RefreshSharedDelegateMissionAck), RefreshSharedDelegateMissionAck.Parser, new string[3] { "Result", "DelegateMissionId", "GuildSeq" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RefreshCooperateDelegateMissionReq), RefreshCooperateDelegateMissionReq.Parser, new string[1] { "DelegateMissionId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RefreshCooperateDelegateMissionAck), RefreshCooperateDelegateMissionAck.Parser, new string[3] { "Result", "DelegateMissionId", "GuildSeq" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UpPendingDelegateMissionIndexReq), UpPendingDelegateMissionIndexReq.Parser, new string[1] { "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UpPendingDelegateMissionIndexAck), UpPendingDelegateMissionIndexAck.Parser, new string[2] { "Result", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UnlockRandomDelegateMissionNtf), UnlockRandomDelegateMissionNtf.Parser, new string[2] { "DelegateMissionId", "AddOrRemove" }, null, null, null)
		}));
	}
}
