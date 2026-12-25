using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class DiceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DiceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpEaWNlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byIhCgtEaWNlSW5mb1JlcRISCgpBY3Rpdml0eUlk\r\n            GAEgASgFIjAKC0RpY2VSb2xsUmVxEhIKCkFjdGl2aXR5SWQYASABKAUSDQoF\r\n            SXNUZW4YAiABKAgi7gEKC0RpY2VSb2xsQWNrEg4KBlJlc3VsdBgBIAEoBRIS\r\n            CgpBY3Rpdml0eUlkGAIgASgFEg0KBUlzVGVuGAMgASgIEhAKCFN0b3BTbG90\r\n            GAQgASgFEhEKCURpY2VSb3VuZBgFIAEoBRISCgpMdWNreVZhbHVlGAYgASgF\r\n            Eg8KB1JvbGxOdW0YByABKAUSDwoHSXNMdWNreRgIIAEoCBI8CgdSZXdhcmRz\r\n            GAkgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0\r\n            ZW1JbmZvEhMKC1Jld2FyZFRpY2tzGAogASgDIkEKF0RpY2VSb3VuZFJld2Fy\r\n            ZENsYWltUmVxEhIKCkFjdGl2aXR5SWQYASABKAUSEgoKQ2xhaW1Sb3VuZBgC\r\n            IAEoBSKPAQoXRGljZVJvdW5kUmV3YXJkQ2xhaW1BY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEhIKCkFjdGl2aXR5SWQYAiABKAUSEgoKQ2xhaW1Sb3VuZBgDIAEoBRI8\r\n            CgdSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0JhZ0l0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(DiceInfoReq), DiceInfoReq.Parser, new string[1] { "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DiceRollReq), DiceRollReq.Parser, new string[2] { "ActivityId", "IsTen" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DiceRollAck), DiceRollAck.Parser, new string[10] { "Result", "ActivityId", "IsTen", "StopSlot", "DiceRound", "LuckyValue", "RollNum", "IsLucky", "Rewards", "RewardTicks" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DiceRoundRewardClaimReq), DiceRoundRewardClaimReq.Parser, new string[2] { "ActivityId", "ClaimRound" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DiceRoundRewardClaimAck), DiceRoundRewardClaimAck.Parser, new string[4] { "Result", "ActivityId", "ClaimRound", "Rewards" }, null, null, null)
		}));
	}
}
