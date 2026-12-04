using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class TreasureChestReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TreasureChestReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxtZXNzYWdlL3RyZWFzdXJlX2NoZXN0LnByb3RvEgtwcm90b19jc21zZxob" + "b2JqZWN0L3RyZWFzdXJlX2NoZXN0LnByb3RvImkKG1NDX05vdGlmeVRpbWVy" + "VHJlYXN1cmVDaGVzdBJKChl0aW1lVHJlYXN1cmVDaGVzdFNsb3RMaXN0GAEg" + "ASgLMicucHJvdG9fb2JqZWN0LlRpbWVUcmVhc3VyZUNoZXN0U2xvdExpc3Qi" + "KgoYQ1NfR2V0VGltZVRyZWFzdXJlUmV3YXJkEg4KBnNsb3RJZBgBIAEoBSKy" + "AQoYU0NfR2V0VGltZVRyZWFzdXJlUmV3YXJkEhEKCWVycm9yQ29kZRgBIAEo" + "BRIOCgZzbG90SWQYAiABKAUSQwoHaXRlbU1hcBgDIAMoCzIyLnByb3RvX2Nz" + "bXNnLlNDX0dldFRpbWVUcmVhc3VyZVJld2FyZC5JdGVtTWFwRW50cnkaLgoM" + "SXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEi" + "OwogU0NfTm90aWZ5VGVtcG9yYXJ5VGltZVRyZWFzdXJlSWQSFwoPdHJlYXN1" + "cmVDaGVzdElkGAEgASgFIl4KI1NDX05vdGlmeVRpbWVUcmVhc3VyZVNsb3RU" + "cmVhc3VyZUlkEg4KBnNsb3RJZBgBIAEoBRIXCg90cmVhc3VyZUNoZXN0SWQY" + "AiABKAUSDgoGc291cmNlGAMgASgFIjwKIUNTX0dldFRlbXBvcmFyeVRpbWVU" + "cmVhc3VyZVJld2FyZBIXCg90cmVhc3VyZUNoZXN0SWQYASABKAUiwQEKG1ND" + "X0dldFRlbXBvcmFyeVRpbWVUcmVhc3VyZRIRCgllcnJvckNvZGUYASABKAUS" + "FwoPdHJlYXN1cmVDaGVzdElkGAIgASgFEkYKB2l0ZW1NYXAYAyADKAsyNS5w" + "cm90b19jc21zZy5TQ19HZXRUZW1wb3JhcnlUaW1lVHJlYXN1cmUuSXRlbU1h" + "cEVudHJ5Gi4KDEl0ZW1NYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUY" + "AiABKAM6AjgBIjoKH0NTX0FiYW5kb25UZW1wb3JhcnlUaW1lVHJlYXN1cmUS" + "FwoPdHJlYXN1cmVDaGVzdElkGAEgASgFIk0KH1NDX0FiYW5kb25UZW1wb3Jh" + "cnlUaW1lVHJlYXN1cmUSEQoJZXJyb3JDb2RlGAEgASgFEhcKD3RyZWFzdXJl" + "Q2hlc3RJZBgCIAEoBSIrChlDU19VbmxvY2tUaW1lVHJlYXN1cmVTbG90Eg4K" + "BnNsb3RJZBgBIAEoBSI+ChlTQ19VbmxvY2tUaW1lVHJlYXN1cmVTbG90EhEK" + "CWVycm9yQ29kZRgBIAEoBRIOCgZzbG90SWQYAiABKAUiLQobQ1NfU2V0VHJl" + "YXN1cmVTbG90U3RhcnRUaW1lEg4KBlNsb3RJZBgBIAEoBSJTChtTQ19TZXRU" + "cmVhc3VyZVNsb3RTdGFydFRpbWUSEQoJZXJyb3JDb2RlGAEgASgFEg4KBnNs" + "b3RJZBgCIAEoBRIRCglzdGFydFRpbWUYAyABKAMiQwodQ1NfTmV4dFVubG9j" + "a1RpbWVUcmVhc3VyZVNsb3QSDgoGc2xvdElkGAEgASgFEhIKCnF1ZXVlSW5k" + "ZXgYAiABKAUiYQodU0NfTmV4dFVubG9ja1RpbWVUcmVhc3VyZVNsb3QSEQoJ" + "ZXJyb3JDb2RlGAEgASgFEhoKEnVubG9ja0NoZXN0SWRRdWV1ZRgCIAMoBRIR" + "CglzdGFydFRpbWUYAyABKAMioQEKGUNTX1VzZVRpbWVUcmVhc3VyZVF1aWNr" + "ZW4SDgoGc2xvdElkGAEgASgFEkQKB2l0ZW1NYXAYAiADKAsyMy5wcm90b19j" + "c21zZy5DU19Vc2VUaW1lVHJlYXN1cmVRdWlja2VuLkl0ZW1NYXBFbnRyeRou" + "CgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4" + "ASJRChlTQ19Vc2VUaW1lVHJlYXN1cmVRdWlja2VuEhEKCWVycm9yQ29kZRgB" + "IAEoBRIOCgZzbG90SWQYAiABKAUSEQoJc3RhcnRUaW1lGAMgASgDQhZaFHB4" + "L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.TreasureChestReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[17]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyTimerTreasureChest), SC_NotifyTimerTreasureChest.Parser, new string[1] { "TimeTreasureChestSlotList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetTimeTreasureReward), CS_GetTimeTreasureReward.Parser, new string[1] { "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetTimeTreasureReward), SC_GetTimeTreasureReward.Parser, new string[3] { "ErrorCode", "SlotId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyTemporaryTimeTreasureId), SC_NotifyTemporaryTimeTreasureId.Parser, new string[1] { "TreasureChestId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyTimeTreasureSlotTreasureId), SC_NotifyTimeTreasureSlotTreasureId.Parser, new string[3] { "SlotId", "TreasureChestId", "Source" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetTemporaryTimeTreasureReward), CS_GetTemporaryTimeTreasureReward.Parser, new string[1] { "TreasureChestId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetTemporaryTimeTreasure), SC_GetTemporaryTimeTreasure.Parser, new string[3] { "ErrorCode", "TreasureChestId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_AbandonTemporaryTimeTreasure), CS_AbandonTemporaryTimeTreasure.Parser, new string[1] { "TreasureChestId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AbandonTemporaryTimeTreasure), SC_AbandonTemporaryTimeTreasure.Parser, new string[2] { "ErrorCode", "TreasureChestId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UnlockTimeTreasureSlot), CS_UnlockTimeTreasureSlot.Parser, new string[1] { "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UnlockTimeTreasureSlot), SC_UnlockTimeTreasureSlot.Parser, new string[2] { "ErrorCode", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SetTreasureSlotStartTime), CS_SetTreasureSlotStartTime.Parser, new string[1] { "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SetTreasureSlotStartTime), SC_SetTreasureSlotStartTime.Parser, new string[3] { "ErrorCode", "SlotId", "StartTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_NextUnlockTimeTreasureSlot), CS_NextUnlockTimeTreasureSlot.Parser, new string[2] { "SlotId", "QueueIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NextUnlockTimeTreasureSlot), SC_NextUnlockTimeTreasureSlot.Parser, new string[3] { "ErrorCode", "UnlockChestIdQueue", "StartTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UseTimeTreasureQuicken), CS_UseTimeTreasureQuicken.Parser, new string[2] { "SlotId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_UseTimeTreasureQuicken), SC_UseTimeTreasureQuicken.Parser, new string[3] { "ErrorCode", "SlotId", "StartTime" }, null, null, null)
		}));
	}
}
