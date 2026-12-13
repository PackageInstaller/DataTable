using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaPlayOffMatchNotifyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaPlayOffMatchNotifyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhUGVha0FyZW5hUGxheU9mZk1hdGNoTm90aWZ5SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i0gEKKUNvbmZpZ0RhdGFQZWFr\r\n            QXJlbmFQbGF5T2ZmTWF0Y2hOb3RpZnlJbmZvEgoKAklEGAIgASgFEh0KFU1h\r\n            cnF1ZWVTZW5kQmVmb3JlVGltZRgDIAEoBRIgChhDb250ZXN0YW50U2VuZEJl\r\n            Zm9yZVRpbWUYBCABKAUSGgoSTWFycXVlZVRpdGxlU3RyS2V5GAUgASgJEhwK\r\n            FE1hcnF1ZWVDb250ZW50U3RyS2V5GAYgASgJEh4KFkNvbnRlc3RhbnROb3Rp\r\n            ZnlTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaPlayOffMatchNotifyInfo), ConfigDataPeakArenaPlayOffMatchNotifyInfo.Parser, new string[6] { "ID", "MarqueeSendBeforeTime", "ContestantSendBeforeTime", "MarqueeTitleStrKey", "MarqueeContentStrKey", "ContestantNotifyStrKey" }, null, null, null)
		}));
	}
}
