using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ProgressRewardReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ProgressRewardReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChRQcm9ncmVzc1Jld2FyZC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iOAoYUHJvZ3Jlc3NSZXdhcmRS\r\n            ZWNlaXZlUmVxEgoKAklkGAEgASgFEhAKCFByb2dyZXNzGAIgASgFIoYBChhQ\r\n            cm9ncmVzc1Jld2FyZFJlY2VpdmVBY2sSDgoGUmVzdWx0GAEgASgFEgoKAklk\r\n            GAIgASgFEhAKCFByb2dyZXNzGAMgASgFEjwKB1Jld2FyZHMYBCADKAsyKy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnBy\r\n            b3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ProgressRewardReceiveReq), ProgressRewardReceiveReq.Parser, new string[2] { "Id", "Progress" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProgressRewardReceiveAck), ProgressRewardReceiveAck.Parser, new string[4] { "Result", "Id", "Progress", "Rewards" }, null, null, null)
		}));
	}
}
