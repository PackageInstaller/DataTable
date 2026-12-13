using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiCatchNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiCatchNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhVGFpV3VYaVNodWFpQ2F0Y2hOb2RlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iyAEKI0NvbmZpZ0RhdGFUYWlXdVhpU2h1\n            YWlDYXRjaE5vZGVJbmZvEgoKAklEGAIgASgFEhUKDUNhdGNoUG9pbnRJZHMY\n            AyADKAUSFQoNTWF4Q2F0Y2hDb3VudBgEIAEoBRIZChFJbml0aWFsQ2F0Y2hD\n            b3VudBgFIAEoBRIiChpSZWNvdmVySW50ZXJ2YWxPdmVycmlkZVNlYxgGIAEo\n            BRIRCglHcmlkVG90YWwYByABKAUSFQoNUGxheUdyaWRDb3VudBgIIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiCatchNodeInfo), ConfigDataTaiWuXiShuaiCatchNodeInfo.Parser, new string[7] { "ID", "CatchPointIds", "MaxCatchCount", "InitialCatchCount", "RecoverIntervalOverrideSec", "GridTotal", "PlayGridCount" }, null, null, null)
		}));
	}
}
