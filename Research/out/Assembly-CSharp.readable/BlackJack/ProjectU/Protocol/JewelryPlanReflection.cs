using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class JewelryPlanReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static JewelryPlanReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChFKZXdlbHJ5UGxhbi5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sGhJDb21tb25EZWZpbmUucHJvdG8iYAoUSmV3ZWxyeVBsYW5VcGRhdGVS\r\n            ZXESSAoPSmV3ZWxyeVBsYW5JbmZvGAEgASgLMi8uQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0pld2VscnlQbGFuSW5mbyJwChRKZXdlbHJ5UGxh\r\n            blVwZGF0ZUFjaxIOCgZSZXN1bHQYASABKAUSSAoPSmV3ZWxyeVBsYW5JbmZv\r\n            GAIgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0pld2Vs\r\n            cnlQbGFuSW5mbyI1ChRKZXdlbHJ5UGxhblJlbW92ZVJlcRIOCgZDaGFySWQY\r\n            ASABKAUSDQoFSW5kZXgYAiABKAUiRQoUSmV3ZWxyeVBsYW5SZW1vdmVBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEg4KBkNoYXJJZBgCIAEoBRINCgVJbmRleBgDIAEo\r\n            BSI0ChNKZXdlbHJ5UGxhbkFwcGx5UmVxEg4KBkNoYXJJZBgBIAEoBRINCgVJ\r\n            bmRleBgCIAEoBSJEChNKZXdlbHJ5UGxhbkFwcGx5QWNrEg4KBlJlc3VsdBgB\r\n            IAEoBRIOCgZDaGFySWQYAiABKAUSDQoFSW5kZXgYAyABKAViBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(JewelryPlanUpdateReq), JewelryPlanUpdateReq.Parser, new string[1] { "JewelryPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JewelryPlanUpdateAck), JewelryPlanUpdateAck.Parser, new string[2] { "Result", "JewelryPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JewelryPlanRemoveReq), JewelryPlanRemoveReq.Parser, new string[2] { "CharId", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JewelryPlanRemoveAck), JewelryPlanRemoveAck.Parser, new string[3] { "Result", "CharId", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JewelryPlanApplyReq), JewelryPlanApplyReq.Parser, new string[2] { "CharId", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(JewelryPlanApplyAck), JewelryPlanApplyAck.Parser, new string[3] { "Result", "CharId", "Index" }, null, null, null)
		}));
	}
}
