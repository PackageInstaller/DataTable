using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class FaBaoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FaBaoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgtGYUJhby5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sGhJD\r\n            b21tb25EZWZpbmUucHJvdG8iaAoZUHJvRmFCYW9Nb2RlTGltaXRPcGVuSW5m\r\n            bxITCgtMaW1pdE1vZGVJZBgBIAEoBRIRCglTdGFydERhdGUYAiABKAMSDwoH\r\n            RW5kRGF0ZRgDIAEoAxISCgpTb3VyY2VGcm9tGAQgASgFIpsCCgxQcm9GYUJh\r\n            b0luZm8SDwoHRmFCYW9JZBgBIAEoBRIOCgZVbkxvY2sYAiABKAgSQAoIQ3Vy\r\n            TGV2ZWwYAyABKAsyLi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            RmFCYW9MZXZlbEluZm8SSAoNU291bFNsb3RJbmZvcxgEIAMoCzIxLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9GYUJhb1NvdWxTbG90SW5mbxIO\r\n            CgZQb2ludHMYBSABKAUSTgoQRW5jaGFudFNsb3RJbmZvcxgGIAMoCzI0LkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9GYUJhb0VuY2hhbnRTbG90\r\n            SW5mbyJZChpQcm9GYUJhb0xpbmJhb0hhbmRib29rSW5mbxIYChBMaW5iYW9I\r\n            YW5kQm9va0lkGAEgASgFEhAKCExpbmJhb0lkGAIgASgFEg8KB0ZhQmFvSWQY\r\n            AyABKAUiNgoRUHJvRmFCYW9DYXJyeUluZm8SDwoHQ2FycnlJZBgBIAEoBRIQ\r\n            CghGYUJhb0lkcxgCIAMoBSIhCg5GYUJhb1VubG9ja1JlcRIPCgdGYUJhb0lk\r\n            GAEgASgFIjEKDkZhQmFvVW5sb2NrQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdG\r\n            YUJhb0lkGAIgASgFIjYKE0ZhQmFvRm9yZ2VBY3RpdmVSZXESDwoHRmFCYW9J\r\n            ZBgBIAEoBRIOCgZTbG90SWQYAiABKAUiRgoTRmFCYW9Gb3JnZUFjdGl2ZUFj\r\n            axIOCgZSZXN1bHQYASABKAUSDwoHRmFCYW9JZBgCIAEoBRIOCgZTbG90SWQY\r\n            AyABKAUiIgoPRmFCYW9MZXZlbFVwUmVxEg8KB0ZhQmFvSWQYASABKAUiMgoP\r\n            RmFCYW9MZXZlbFVwQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdGYUJhb0lkGAIg\r\n            ASgFIjkKFkZhQmFvU291bFNsb3RVbmxvY2tSZXESDwoHRmFCYW9JZBgBIAEo\r\n            BRIOCgZTbG90SWQYAiABKAUiSQoWRmFCYW9Tb3VsU2xvdFVubG9ja0FjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHRmFCYW9JZBgCIAEoBRIOCgZTbG90SWQYAyAB\r\n            KAUiOgoXRmFCYW9Tb3VsU2xvdExldmVsVXBSZXESDwoHRmFCYW9JZBgBIAEo\r\n            BRIOCgZTbG90SWQYAiABKAUiSgoXRmFCYW9Tb3VsU2xvdExldmVsVXBBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEg8KB0ZhQmFvSWQYAiABKAUSDgoGU2xvdElkGAMg\r\n            ASgFIlgKG0ZhQmFvU291bFNsb3RMaW5iYW9FcXVpcFJlcRIPCgdGYUJhb0lk\r\n            GAEgASgFEg4KBlNsb3RJZBgCIAEoBRIYChBMaW5iYW9IYW5kQm9va0lkGAMg\r\n            ASgFImgKG0ZhQmFvU291bFNsb3RMaW5iYW9FcXVpcEFjaxIOCgZSZXN1bHQY\r\n            ASABKAUSDwoHRmFCYW9JZBgCIAEoBRIOCgZTbG90SWQYAyABKAUSGAoQTGlu\r\n            YmFvSGFuZEJvb2tJZBgEIAEoBSItChVGYUJhb0xpbmJhb0V4dHJhY3RSZXES\r\n            FAoMRXh0cmFjdENvdW50GAEgASgFIpcBChVGYUJhb0xpbmJhb0V4dHJhY3RB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhQKDEV4dHJhY3RDb3VudBgCIAEoBRIWCg5Q\r\n            ZXJNYXRlcmlhbE51bRgDIAEoBRJACgtMaW5iYW9JdGVtcxgEIAMoCzIrLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyJLChNG\r\n            YUJhb0VuY2hhbnRDaGFyUmVxEg8KB0ZhQmFvSWQYASABKAUSDgoGU2xvdElk\r\n            GAIgASgFEhMKC0NoYXJhY3RlcklkGAMgASgFIlsKE0ZhQmFvRW5jaGFudENo\r\n            YXJBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0ZhQmFvSWQYAiABKAUSDgoGU2xv\r\n            dElkGAMgASgFEhMKC0NoYXJhY3RlcklkGAQgASgFIjkKFkZhQmFvQ2FycnlT\r\n            bG90RXF1aXBSZXESDgoGU2xvdElkGAEgASgFEg8KB0ZhQmFvSWQYAiABKAUi\r\n            SQoWRmFCYW9DYXJyeVNsb3RFcXVpcEFjaxIOCgZSZXN1bHQYASABKAUSDgoG\r\n            U2xvdElkGAIgASgFEg8KB0ZhQmFvSWQYAyABKAUiXwoeRmFCYW9MaW5iYW9G\r\n            cmFnbWVudEV4Y2hhbmdlUmVxEj0KCU1hdGVyaWFscxgBIAMoCzIqLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9EaWN0aW9uYXJ5Im8KHkZhQmFv\r\n            TGluYmFvRnJhZ21lbnRFeGNoYW5nZUFjaxIOCgZSZXN1bHQYASABKAUSPQoJ\r\n            TWF0ZXJpYWxzGAIgAygLMiouQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0RpY3Rpb25hcnliBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[24]
		{
			new GeneratedClrTypeInfo(typeof(ProFaBaoModeLimitOpenInfo), ProFaBaoModeLimitOpenInfo.Parser, new string[4] { "LimitModeId", "StartDate", "EndDate", "SourceFrom" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProFaBaoInfo), ProFaBaoInfo.Parser, new string[6] { "FaBaoId", "UnLock", "CurLevel", "SoulSlotInfos", "Points", "EnchantSlotInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProFaBaoLinbaoHandbookInfo), ProFaBaoLinbaoHandbookInfo.Parser, new string[3] { "LinbaoHandBookId", "LinbaoId", "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProFaBaoCarryInfo), ProFaBaoCarryInfo.Parser, new string[2] { "CarryId", "FaBaoIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoUnlockReq), FaBaoUnlockReq.Parser, new string[1] { "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoUnlockAck), FaBaoUnlockAck.Parser, new string[2] { "Result", "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoForgeActiveReq), FaBaoForgeActiveReq.Parser, new string[2] { "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoForgeActiveAck), FaBaoForgeActiveAck.Parser, new string[3] { "Result", "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLevelUpReq), FaBaoLevelUpReq.Parser, new string[1] { "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLevelUpAck), FaBaoLevelUpAck.Parser, new string[2] { "Result", "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotUnlockReq), FaBaoSoulSlotUnlockReq.Parser, new string[2] { "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotUnlockAck), FaBaoSoulSlotUnlockAck.Parser, new string[3] { "Result", "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotLevelUpReq), FaBaoSoulSlotLevelUpReq.Parser, new string[2] { "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotLevelUpAck), FaBaoSoulSlotLevelUpAck.Parser, new string[3] { "Result", "FaBaoId", "SlotId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotLinbaoEquipReq), FaBaoSoulSlotLinbaoEquipReq.Parser, new string[3] { "FaBaoId", "SlotId", "LinbaoHandBookId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoSoulSlotLinbaoEquipAck), FaBaoSoulSlotLinbaoEquipAck.Parser, new string[4] { "Result", "FaBaoId", "SlotId", "LinbaoHandBookId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLinbaoExtractReq), FaBaoLinbaoExtractReq.Parser, new string[1] { "ExtractCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLinbaoExtractAck), FaBaoLinbaoExtractAck.Parser, new string[4] { "Result", "ExtractCount", "PerMaterialNum", "LinbaoItems" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoEnchantCharReq), FaBaoEnchantCharReq.Parser, new string[3] { "FaBaoId", "SlotId", "CharacterId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoEnchantCharAck), FaBaoEnchantCharAck.Parser, new string[4] { "Result", "FaBaoId", "SlotId", "CharacterId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoCarrySlotEquipReq), FaBaoCarrySlotEquipReq.Parser, new string[2] { "SlotId", "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoCarrySlotEquipAck), FaBaoCarrySlotEquipAck.Parser, new string[3] { "Result", "SlotId", "FaBaoId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLinbaoFragmentExchangeReq), FaBaoLinbaoFragmentExchangeReq.Parser, new string[1] { "Materials" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoLinbaoFragmentExchangeAck), FaBaoLinbaoFragmentExchangeAck.Parser, new string[2] { "Result", "Materials" }, null, null, null)
		}));
	}
}
