using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BackFlowReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BackFlowReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5CYWNrRmxvdy5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iMwohQmFja0Zsb3dIZWFkbGluZXNSZWNl\r\n            aXZlUmV3YXJkUmVxEg4KBkNvbmZJZBgBIAEoBSKBAQohQmFja0Zsb3dIZWFk\r\n            bGluZXNSZWNlaXZlUmV3YXJkQWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZDb25m\r\n            SWQYAiABKAUSPAoHUmV3YXJkcxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(BackFlowHeadlinesReceiveRewardReq), BackFlowHeadlinesReceiveRewardReq.Parser, new string[1] { "ConfId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BackFlowHeadlinesReceiveRewardAck), BackFlowHeadlinesReceiveRewardAck.Parser, new string[3] { "Result", "ConfId", "Rewards" }, null, null, null)
		}));
	}
}
