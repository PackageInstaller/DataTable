using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class PassLevelRecordReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PassLevelRecordReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVQYXNzTGV2ZWxSZWNvcmQucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIlsKGlByb1Bhc3NMZXZlbFJl\r\n            Y29yZENoYXJJbmZvEg4KBkNoYXJJZBgBIAEoBRINCgVMZXZlbBgCIAEoBRIO\r\n            CgZTa2luSWQYAyABKAUSDgoGUmFyaXR5GAQgASgFIqoBCh1Qcm9QYXNzTGV2\r\n            ZWxSZWNvcmRTdW1tYXJ5SW5mbxIRCglUdXJuQ291bnQYASABKAUSEwoLQmF0\r\n            dGxlUG93ZXIYAiABKAUSTQoMQ2hhckluZm9MaXN0GAMgAygLMjcuQmxhY2tK\r\n            YWNrLlByb2plY3RVLlByb3RvY29sLlByb1Bhc3NMZXZlbFJlY29yZENoYXJJ\r\n            bmZvEhIKCkluc3RhbmNlSWQYBCABKAQiTQogR2V0UGFzc0xldmVsUmVjb3Jk\r\n            U3VtbWFyeUluZm9SZXESEgoKQmF0dGxlVHlwZRgBIAEoBRIVCg1CYXR0bGVT\r\n            Y2VuZUlkGAIgASgFIrIBCiBHZXRQYXNzTGV2ZWxSZWNvcmRTdW1tYXJ5SW5m\r\n            b0FjaxIOCgZSZXN1bHQYASABKAUSEgoKQmF0dGxlVHlwZRgCIAEoBRIVCg1C\r\n            YXR0bGVTY2VuZUlkGAMgASgFElMKD1N1bW1hcnlJbmZvTGlzdBgEIAMoCzI6\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9QYXNzTGV2ZWxSZWNv\r\n            cmRTdW1tYXJ5SW5mbyJiCiFHZXRQYXNzTGV2ZWxSZWNvcmRCYXR0bGVSZWNv\r\n            cmRSZXESEgoKQmF0dGxlVHlwZRgBIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAIg\r\n            ASgFEhIKCkluc3RhbmNlSWQYAyABKAQitgEKIUdldFBhc3NMZXZlbFJlY29y\r\n            ZEJhdHRsZVJlY29yZEFjaxIOCgZSZXN1bHQYASABKAUSEgoKQmF0dGxlVHlw\r\n            ZRgCIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAMgASgFEhIKCkluc3RhbmNlSWQY\r\n            BCABKAQSQgoMQmF0dGxlUmVjb3JkGAUgASgLMiwuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZGIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(ProPassLevelRecordCharInfo), ProPassLevelRecordCharInfo.Parser, new string[4] { "CharId", "Level", "SkinId", "Rarity" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProPassLevelRecordSummaryInfo), ProPassLevelRecordSummaryInfo.Parser, new string[4] { "TurnCount", "BattlePower", "CharInfoList", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPassLevelRecordSummaryInfoReq), GetPassLevelRecordSummaryInfoReq.Parser, new string[2] { "BattleType", "BattleSceneId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPassLevelRecordSummaryInfoAck), GetPassLevelRecordSummaryInfoAck.Parser, new string[4] { "Result", "BattleType", "BattleSceneId", "SummaryInfoList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPassLevelRecordBattleRecordReq), GetPassLevelRecordBattleRecordReq.Parser, new string[3] { "BattleType", "BattleSceneId", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPassLevelRecordBattleRecordAck), GetPassLevelRecordBattleRecordAck.Parser, new string[5] { "Result", "BattleType", "BattleSceneId", "InstanceId", "BattleRecord" }, null, null, null)
		}));
	}
}
