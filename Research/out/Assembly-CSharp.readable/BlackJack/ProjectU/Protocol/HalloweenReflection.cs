using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class HalloweenReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static HalloweenReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9IYWxsb3dlZW4ucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIjEKHkhhbGxvd2VlblJlY2VpdmVHcm91\r\n            cFJld2FyZFJlcRIPCgdHcm91cElkGAEgASgFIn8KHkhhbGxvd2VlblJlY2Vp\r\n            dmVHcm91cFJld2FyZEFjaxIOCgZSZXN1bHQYASABKAUSDwoHR3JvdXBJZBgC\r\n            IAEoBRI8CgdSZXdhcmRzGAMgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JhZ0l0ZW1JbmZvIioKF0hhbGxvd2VlbkJhdHRsZVN0YXJ0\r\n            UmVxEg8KB0xldmVsSWQYASABKAUifgoXSGFsbG93ZWVuQmF0dGxlU3RhcnRB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSQgoJQmVnaW5J\r\n            bmZvGAMgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0Jh\r\n            dHRsZUJlZ2luSW5mbyK3AQoYSGFsbG93ZWVuQmF0dGxlRmluaXNoUmVxEg8K\r\n            B0xldmVsSWQYASABKAUSPAoGUmVjb3JkGAIgASgLMiwuQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNz\r\n            SW5mbxgDIAEoCzI0LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YXR0bGVTdGF0aXN0aWNzSW5mbyKIAQoYSGFsbG93ZWVuQmF0dGxlRmluaXNo\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIgASgFEg0KBUlzV2lu\r\n            GAMgASgIEjwKB1Jld2FyZHMYBCADKAsyKy5CbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(HalloweenReceiveGroupRewardReq), HalloweenReceiveGroupRewardReq.Parser, new string[1] { "GroupId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HalloweenReceiveGroupRewardAck), HalloweenReceiveGroupRewardAck.Parser, new string[3] { "Result", "GroupId", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HalloweenBattleStartReq), HalloweenBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HalloweenBattleStartAck), HalloweenBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HalloweenBattleFinishReq), HalloweenBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HalloweenBattleFinishAck), HalloweenBattleFinishAck.Parser, new string[4] { "Result", "LevelId", "IsWin", "Rewards" }, null, null, null)
		}));
	}
}
