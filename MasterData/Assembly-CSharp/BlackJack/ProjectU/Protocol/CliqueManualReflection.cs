using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CliqueManualReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CliqueManualReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJDbGlxdWVNYW51YWwucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIicKGUNsaXF1ZU1pc3Npb25HZXRS\r\n            ZXdhcmRSZXESCgoCSWQYASABKAUidQoZQ2xpcXVlTWlzc2lvbkdldFJld2Fy\r\n            ZEFjaxIOCgZSZXN1bHQYASABKAUSCgoCaWQYAiABKAUSPAoHUmV3YXJkcxgD\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVt\r\n            SW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(CliqueMissionGetRewardReq), CliqueMissionGetRewardReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CliqueMissionGetRewardAck), CliqueMissionGetRewardAck.Parser, new string[3] { "Result", "id", "Rewards" }, null, null, null)
		}));
	}
}
