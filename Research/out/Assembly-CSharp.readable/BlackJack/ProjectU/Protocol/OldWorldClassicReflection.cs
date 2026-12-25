using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class OldWorldClassicReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static OldWorldClassicReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVPbGRXb3JsZENsYXNzaWMucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIkIKJk9sZFdvcmxkQ2xhc3Np\r\n            c1dlZWtseVRyZWFzdXJlQm94R2V0UmVxEhgKEEdhbWVGdW5jdGlvblR5cGUY\r\n            ASABKAUikAEKJk9sZFdvcmxkQ2xhc3Npc1dlZWtseVRyZWFzdXJlQm94R2V0\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIYChBHYW1lRnVuY3Rpb25UeXBlGAIgASgF\r\n            EjwKB1Jld2FyZHMYAyADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2wuUHJvQmFnSXRlbUluZm8iJQojT2xkV29ybGRDbGFzc2lzV2Vla2x5Q3Vy\r\n            cmVuY3lHZXRSZXEicwojT2xkV29ybGRDbGFzc2lzV2Vla2x5Q3VycmVuY3lH\r\n            ZXRBY2sSDgoGUmVzdWx0GAEgASgFEjwKB1Jld2FyZHMYAiADKAsyKy5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3Rv\r\n            Mw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(OldWorldClassisWeeklyTreasureBoxGetReq), OldWorldClassisWeeklyTreasureBoxGetReq.Parser, new string[1] { "GameFunctionType" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldWorldClassisWeeklyTreasureBoxGetAck), OldWorldClassisWeeklyTreasureBoxGetAck.Parser, new string[3] { "Result", "GameFunctionType", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldWorldClassisWeeklyCurrencyGetReq), OldWorldClassisWeeklyCurrencyGetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(OldWorldClassisWeeklyCurrencyGetAck), OldWorldClassisWeeklyCurrencyGetAck.Parser, new string[2] { "Result", "Rewards" }, null, null, null)
		}));
	}
}
