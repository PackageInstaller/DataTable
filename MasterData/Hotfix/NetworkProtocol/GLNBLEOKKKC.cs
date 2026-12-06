using System;
using Google.Protobuf.Reflection;

public static class GLNBLEOKKKC
{
	private static FileDescriptor PIJAIFNMPPK;

	public static FileDescriptor AJBGJDMNCDO => PIJAIFNMPPK;

	static GLNBLEOKKKC()
	{
		PIJAIFNMPPK = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdiYXR0bGVfc3luYy9za2lsbC5wcm90bxIPYmF0dGxlX3N5bmNfbXNnGhZi" + "YXR0bGVfc3luYy9kYXRhLnByb3RvGhxiYXR0bGVfc3luYy9kZWx0YV9kYXRh" + "LnByb3RvIvkFCg9Ta2lsbEluc3RhbmNlUEISCgoCSUQYASABKAUSOAoPQXBw" + "ZW5kZWRSZXN1bHRzGAIgAygLMh8uYmF0dGxlX3N5bmNfbXNnLk1vZGlmaWVk" + "RGF0YVBCEjcKD01haW5Ta2lsbFJlc3VsdBgDIAEoCzIeLmJhdHRsZV9zeW5j" + "X21zZy5Ta2lsbFJlc3VsdFBCEjcKD1N1YlNraWxsUmVzdWx0cxgEIAMoCzIe" + "LmJhdHRsZV9zeW5jX21zZy5Ta2lsbFJlc3VsdFBCEi4KC0lucHV0VGFyZ2V0" + "GAUgASgLMhkuYmF0dGxlX3N5bmNfbXNnLlRhcmdldFBCEhkKEVJlcGxhY2VT" + "dWJTa2lsbElEGAYgASgNEhQKDE1vdmVtZW50VHlwZRgHIAEoBRIYChBTa2ls" + "bFN0YXJ0R3JpZElkGAggASgNEhQKDEF0dGFja0dyaWRJZBgJIAEoDRIXCg9T" + "a2lsbE1vdmVHcmlkSWQYCiABKA0SFwoPTW92ZVN0YXJ0R3JpZElkGAsgASgN" + "EhQKDENob29zZUdyaWRJZBgMIAEoDRI4Cg5JbnRlcnJ1cHRTa2lsbBgNIAEo" + "CzIgLmJhdHRsZV9zeW5jX21zZy5JbnRlcnJ1cHRJbmZvUEISIAoYQ29udGFj" + "dGVkTWFnaWNGaWVsZEdyaWRzGA4gAygNEhYKDlN1cHByZXNzUm9sZUlEGA8g" + "AygDEhYKDklzU3VwcG9ydFNraWxsGBAgASgIEhEKCUlzU3VjY2VzcxgRIAEo" + "CBIVCg1UcmlnZ2VyQnVmZklkGBIgASgFEjgKD1NraWxsRW5kUmVzdWx0cxgT" + "IAMoCzIfLmJhdHRsZV9zeW5jX21zZy5Nb2RpZmllZERhdGFQQhIaChJUcmln" + "Z2VyQnVmZk93bmVySWQYFCABKAMSEwoLTWFpblNraWxsSWQYFSABKAUSNAoM" + "dm9sbGV5X3NraWxsGBYgAygLMh4uYmF0dGxlX3N5bmNfbXNnLlZvbGxleVNr" + "aWxsUEIingIKDVZvbGxleVNraWxsUEISCgoCSUQYASABKAMSNwoPTWFpblNr" + "aWxsUmVzdWx0GAIgASgLMh4uYmF0dGxlX3N5bmNfbXNnLlNraWxsUmVzdWx0" + "UEISNwoPU3ViU2tpbGxSZXN1bHRzGAMgAygLMh4uYmF0dGxlX3N5bmNfbXNn" + "LlNraWxsUmVzdWx0UEISLgoLSW5wdXRUYXJnZXQYBCABKAsyGS5iYXR0bGVf" + "c3luY19tc2cuVGFyZ2V0UEISGQoRUmVwbGFjZVN1YlNraWxsSUQYBSABKA0S" + "GAoQU2tpbGxTdGFydEdyaWRJZBgGIAEoDRIUCgxBdHRhY2tHcmlkSWQYByAB" + "KA0SFAoMQ2hvb3NlR3JpZElkGAggASgNIsIBChJEaXNwbGFjZW1lbnRTeW5j" + "UEISDwoHTWFrZXJJZBgBIAEoAxIQCghUYXJnZXRJZBgCIAEoAxIQCghGYWxs" + "R3JpZBgDIAEoDRIQCghTdG9wR3JpZBgEIAEoDRIoCglEaXJlY3Rpb24YBSAB" + "KAsyFS5iYXR0bGVfc3luY19tc2cuVmVjMxIUCgxTa2lsbFRhYmxlSWQYBiAB" + "KAUSFAoMVGhyb3VnaFJvbGVzGAcgAygDEg8KB0hpdFR5cGUYCCABKAUiSwoP" + "SW50ZXJydXB0SW5mb1BCEhsKE0ludGVycnVwdFNraWxsSW5kZXgYASABKAUS" + "GwoTSW50ZXJydXB0U2tpbGxDb3VudBgCIAEoBSLeAQoNU2tpbGxSZXN1bHRQ" + "QhINCgVTdGNJRBgBIAEoDRIqCgdUYXJnZXRzGAIgAygLMhkuYmF0dGxlX3N5" + "bmNfbXNnLlRhcmdldFBCEjYKDVNvdXJjZVJlc3VsdHMYAyADKAsyHy5iYXR0" + "bGVfc3luY19tc2cuU291cmNlUmVzdWx0UEISMQoKUmFuZ2VTaGFwZRgEIAEo" + "CzIdLmJhdHRsZV9zeW5jX21zZy5TaGFwZVBhcmFtUEISEwoLRWxlbWVudFdl" + "YWsYBSABKAUSEgoKV2VhcG9uV2VhaxgGIAEoBSKWBQoOU291cmNlUmVzdWx0" + "UEISEgoKUmVzdWx0VHlwZRgBIAEoBRI2Cg1Nb2RpZmllZERhdGFzGAIgAygL" + "Mh8uYmF0dGxlX3N5bmNfbXNnLk1vZGlmaWVkRGF0YVBCEjMKCkJ1ZmZSZXN1" + "bHQYZCABKAsyHS5iYXR0bGVfc3luY19tc2cuQnVmZlJlc3VsdFBCSAASNwoM" + "Q2hhcmdlUmVzdWx0GGYgASgLMh8uYmF0dGxlX3N5bmNfbXNnLkNoYXJnZVJl" + "c3VsdFBCSAASOwoOTW92ZW1lbnRSZXN1bHQYZyABKAsyIS5iYXR0bGVfc3lu" + "Y19tc2cuTW92ZW1lbnRSZXN1bHRQQkgAEkMKEk1hc3NUcmFuc21pdFJlc3Vs" + "dBhpIAEoCzIlLmJhdHRsZV9zeW5jX21zZy5NYXNzVHJhbnNtaXRSZXN1bHRQ" + "QkgAEjUKC0JhdGNoUmVzdWx0GGogASgLMh4uYmF0dGxlX3N5bmNfbXNnLkJh" + "dGNoUmVzdWx0UEJIABJFChRTZWxmVGVsZXBvcnRSZXN1bHRQQhhrIAEoCzIl" + "LmJhdHRsZV9zeW5jX21zZy5TZWxmVGVsZXBvcnRSZXN1bHRQQkgAEk0KGEN1" + "c3RvbWl6ZWRDaGFyZ2VSZXN1bHRQQhhsIAEoCzIpLmJhdHRsZV9zeW5jX21z" + "Zy5DdXN0b21pemVkQ2hhcmdlUmVzdWx0UEJIABI3CgxBYm9hcmRSZXN1bHQY" + "bSABKAsyHy5iYXR0bGVfc3luY19tc2cuQWJvYXJkUmVzdWx0UEJIABI3CgxS" + "b3RhdGVSZXN1bHQYbiABKAsyHy5iYXR0bGVfc3luY19tc2cuUm90YXRlUmVz" + "dWx0UEJIAEIJCgdzdWJ0eXBlIkcKDUJhdGNoUmVzdWx0UEISNgoNVGFyZ2V0" + "UmVzdWx0cxgBIAMoCzIfLmJhdHRsZV9zeW5jX21zZy5UYXJnZXRSZXN1bHRQ" + "QiJzCg5UYXJnZXRSZXN1bHRQQhIpCgZUYXJnZXQYASABKAsyGS5iYXR0bGVf" + "c3luY19tc2cuVGFyZ2V0UEISNgoNU291cmNlUmVzdWx0cxgDIAMoCzIfLmJh" + "dHRsZV9zeW5jX21zZy5Tb3VyY2VSZXN1bHRQQiIeCgxCdWZmUmVzdWx0UEIS" + "DgoGQnVmZklkGAEgASgFIp8CCg5DaGFyZ2VSZXN1bHRQQhIWCg5EaXNwbGFj" + "ZW1lbnRJZBgBIAEoDRI7Cg5DaGFyZ2VTeW5jRGF0YRgCIAEoCzIjLmJhdHRs" + "ZV9zeW5jX21zZy5EaXNwbGFjZW1lbnRTeW5jUEISPgoOVGhyb3VnaFJlc3Vs" + "dHMYAyADKAsyJi5iYXR0bGVfc3luY19tc2cuQ2hhcmdlVGhyb3VnaFJlc3Vs" + "dFBCEjsKEktub2NrTW9kaWZpZWREYXRhcxgEIAMoCzIfLmJhdHRsZV9zeW5j" + "X21zZy5Nb2RpZmllZERhdGFQQhI7CgxLbm9ja1Jlc3VsdHMYBSADKAsyJS5i" + "YXR0bGVfc3luY19tc2cuRGlzcGxhY2VtZW50UmVzdWx0UEIiYQoVQ2hhcmdl" + "VGhyb3VnaFJlc3VsdFBCEhAKCFRhcmdldElEGAEgASgDEjYKDVRhcmdldFJl" + "c3VsdHMYAiADKAsyHy5iYXR0bGVfc3luY19tc2cuTW9kaWZpZWREYXRhUEIi" + "uwEKFERpc3BsYWNlbWVudFJlc3VsdFBCEhYKDkRpc3BsYWNlbWVudElkGAEg" + "ASgNEhAKCFRhcmdldElEGAIgASgDEkEKFERpc3BsYWNlbWVudFN5bmNEYXRh" + "GAMgASgLMiMuYmF0dGxlX3N5bmNfbXNnLkRpc3BsYWNlbWVudFN5bmNQQhI2" + "Cg1UYXJnZXRSZXN1bHRzGAQgAygLMh8uYmF0dGxlX3N5bmNfbXNnLk1vZGlm" + "aWVkRGF0YVBCIjYKEFRyYW5zbWl0UmVzdWx0UEISEAoIVGFyZ2V0SUQYASAB" + "KAMSEAoIU3RvcEdyaWQYAiABKA0iUAoUTWFzc1RyYW5zbWl0UmVzdWx0UEIS" + "OAoNVGFyZ2V0UmVzdWx0cxgBIAMoCzIhLmJhdHRsZV9zeW5jX21zZy5UcmFu" + "c21pdFJlc3VsdFBCIo8BChRTZWxmVGVsZXBvcnRSZXN1bHRQQhI4Cg1UYXJn" + "ZXRSZXN1bHRzGAEgAygLMiEuYmF0dGxlX3N5bmNfbXNnLlRyYW5zbWl0UmVz" + "dWx0UEISPQoSU2VsZlRyYW5zbWl0UmVzdWx0GAIgASgLMiEuYmF0dGxlX3N5" + "bmNfbXNnLlRyYW5zbWl0UmVzdWx0UEIiTwoYQ3VzdG9taXplZENoYXJnZVJl" + "c3VsdFBCEg8KB01ha2VySUQYASABKAMSEAoIU3RvcEdyaWQYAiABKA0SEAoI" + "VGFyZ2V0SUQYAyABKAMiRQoOQWJvYXJkUmVzdWx0UEISDwoHTWFrZXJJZBgB" + "IAEoAxIQCghUYXJnZXRJZBgCIAEoAxIQCghTdG9wR3JpZBgDIAEoDSJQChBN" + "b3ZlbWVudFJlc3VsdFBCEjwKDVRhcmdldFJlc3VsdHMYASADKAsyJS5iYXR0" + "bGVfc3luY19tc2cuRGlzcGxhY2VtZW50UmVzdWx0UEIiSgoOUm90YXRlUmVz" + "dWx0UEISEAoIT2JqZWN0SWQYASABKAMSJgoHRm9yd2FyZBgCIAEoCzIVLmJh" + "dHRsZV9zeW5jX21zZy5WZWMzQh9aHWV4aWxpdW0vcHJvdG8vYmF0dGxlX3N5" + "bmNfbXNnYgZwcm90bzM="), new FileDescriptor[2]
		{
			LNNLCJNMLAG.AJBGJDMNCDO,
			MPBGKOFLLMF.AJBGJDMNCDO
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[19]
		{
			new GeneratedClrTypeInfo(typeof(IFJCENJHPJC), IFJCENJHPJC.IDHIIDONIOL, new string[22]
			{
				"ID", "AppendedResults", "MainSkillResult", "SubSkillResults", "InputTarget", "ReplaceSubSkillID", "MovementType", "SkillStartGridId", "AttackGridId", "SkillMoveGridId",
				"MoveStartGridId", "ChooseGridId", "InterruptSkill", "ContactedMagicFieldGrids", "SuppressRoleID", "IsSupportSkill", "IsSuccess", "TriggerBuffId", "SkillEndResults", "TriggerBuffOwnerId",
				"MainSkillId", "VolleySkill"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GGIAAFEAFKI), GGIAAFEAFKI.IDHIIDONIOL, new string[8] { "ID", "MainSkillResult", "SubSkillResults", "InputTarget", "ReplaceSubSkillID", "SkillStartGridId", "AttackGridId", "ChooseGridId" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(JNNOPMJGDFF), JNNOPMJGDFF.IDHIIDONIOL, new string[8] { "MakerId", "TargetId", "FallGrid", "StopGrid", "Direction", "SkillTableId", "ThroughRoles", "HitType" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MHFHHPEONLH), MHFHHPEONLH.IDHIIDONIOL, new string[2] { "InterruptSkillIndex", "InterruptSkillCount" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(JAJPAGIEILM), JAJPAGIEILM.IDHIIDONIOL, new string[6] { "StcID", "Targets", "SourceResults", "RangeShape", "ElementWeak", "WeaponWeak" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(FNMEMOPNLLJ), FNMEMOPNLLJ.IDHIIDONIOL, new string[11]
			{
				"ResultType", "ModifiedDatas", "BuffResult", "ChargeResult", "MovementResult", "MassTransmitResult", "BatchResult", "SelfTeleportResultPB", "CustomizedChargeResultPB", "AboardResult",
				"RotateResult"
			}, new string[1] { "Subtype" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GCHNIIDFKPL), GCHNIIDFKPL.IDHIIDONIOL, new string[1] { "TargetResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(NHCDBDGHMLG), NHCDBDGHMLG.IDHIIDONIOL, new string[2] { "Target", "SourceResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GNLCCKMBEMN), GNLCCKMBEMN.IDHIIDONIOL, new string[1] { "BuffId" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AGDAOKGJLOM), AGDAOKGJLOM.IDHIIDONIOL, new string[5] { "DisplacementId", "ChargeSyncData", "ThroughResults", "KnockModifiedDatas", "KnockResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PDIGOCPAIDE), PDIGOCPAIDE.IDHIIDONIOL, new string[2] { "TargetID", "TargetResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PBNNMNLLBDO), PBNNMNLLBDO.IDHIIDONIOL, new string[4] { "DisplacementId", "TargetID", "DisplacementSyncData", "TargetResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GGDOJHAJOOC), GGDOJHAJOOC.IDHIIDONIOL, new string[2] { "TargetID", "StopGrid" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(FEJAFALBCFB), FEJAFALBCFB.IDHIIDONIOL, new string[1] { "TargetResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(KGLDGJKODAC), KGLDGJKODAC.IDHIIDONIOL, new string[2] { "TargetResults", "SelfTransmitResult" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HEPCNBNNHLC), HEPCNBNNHLC.IDHIIDONIOL, new string[3] { "MakerID", "StopGrid", "TargetID" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MHJENMPDLOM), MHJENMPDLOM.IDHIIDONIOL, new string[3] { "MakerId", "TargetId", "StopGrid" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(NCBFPNABIOG), NCBFPNABIOG.IDHIIDONIOL, new string[1] { "TargetResults" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MLOILAHJBKM), MLOILAHJBKM.IDHIIDONIOL, new string[2] { "ObjectId", "Forward" }, null, null, null, null)
		}));
	}
}
