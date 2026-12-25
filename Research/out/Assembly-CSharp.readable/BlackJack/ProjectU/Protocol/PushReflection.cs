using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class PushReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PushReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpQdXNoLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byJHCg9QdXNoSW5mb0luaXRSZXESEgoKRGV2aWNl\r\n            VHlwZRgBIAEoBRIRCglDaGFubmVsSWQYAiABKAkSDQoFVG9rZW4YAyABKAki\r\n            IQoPUHVzaEluZm9Jbml0QWNrEg4KBlJlc3VsdBgBIAEoBSI9ChJPcGVyYXRl\r\n            UHVzaFR5cGVSZXESFQoNSXNPcGVuT3BlcmF0ZRgBIAEoCBIQCghQdXNoVHlw\r\n            ZRgCIAEoBSJNChJPcGVyYXRlUHVzaFR5cGVBY2sSDgoGUmVzdWx0GAEgASgF\r\n            EhUKDUlzT3Blbk9wZXJhdGUYAiABKAgSEAoIUHVzaFR5cGUYAyABKAUiEgoQ\r\n            R2V0UHVzaFJld2FyZFJlcSJgChBHZXRQdXNoUmV3YXJkQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRI8CgdSZXdhcmRzGAIgAygLMisuQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(PushInfoInitReq), PushInfoInitReq.Parser, new string[3] { "DeviceType", "ChannelId", "Token" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PushInfoInitAck), PushInfoInitAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OperatePushTypeReq), OperatePushTypeReq.Parser, new string[2] { "IsOpenOperate", "PushType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OperatePushTypeAck), OperatePushTypeAck.Parser, new string[3] { "Result", "IsOpenOperate", "PushType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPushRewardReq), GetPushRewardReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetPushRewardAck), GetPushRewardAck.Parser, new string[2] { "Result", "Rewards" }, null, null, null)
		}));
	}
}
