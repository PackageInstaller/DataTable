using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ShrineReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShrineReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgxTaHJpbmUucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbBoS\r\n            Q29tbW9uRGVmaW5lLnByb3RvIgwKClRyaWJ1dGVSZXEiHAoKVHJpYnV0ZUFj\r\n            axIOCgZSZXN1bHQYASABKAUiFAoSR2V0U2hyaW5lUmV3YXJkUmVxIpoCChJH\r\n            ZXRTaHJpbmVSZXdhcmRBY2sSDgoGUmVzdWx0GAEgASgFEhIKClJld2FyZFR5\r\n            cGUYAiABKAUSFQoNQm9udXNSZXdhcmRJZBgDIAEoBRJACgtEYWlseVJld2Fy\r\n            ZBgEIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJ\r\n            dGVtSW5mbxJACgtCb251c1Jld2FyZBgFIAMoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbxJFChBBY2N1bXVsYXRlUmV3\r\n            YXJkGAYgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            Z0l0ZW1JbmZvIicKE1NocmluZVNob3dDaGFuZ2VSZXESEAoIU2hyaW5lSWQY\r\n            AiABKAUiNwoTU2hyaW5lU2hvd0NoYW5nZUFjaxIOCgZSZXN1bHQYASABKAUS\r\n            EAoIU2hyaW5lSWQYAiABKAViBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(TributeReq), TributeReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(TributeAck), TributeAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetShrineRewardReq), GetShrineRewardReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetShrineRewardAck), GetShrineRewardAck.Parser, new string[6] { "Result", "RewardType", "BonusRewardId", "DailyReward", "BonusReward", "AccumulateReward" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShrineShowChangeReq), ShrineShowChangeReq.Parser, new string[1] { "ShrineId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShrineShowChangeAck), ShrineShowChangeAck.Parser, new string[2] { "Result", "ShrineId" }, null, null, null)
		}));
	}
}
