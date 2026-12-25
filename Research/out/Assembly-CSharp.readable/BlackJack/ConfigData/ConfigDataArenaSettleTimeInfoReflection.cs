using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaSettleTimeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaSettleTimeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQXJlbmFTZXR0bGVUaW1lSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iaQodQ29uZmlnRGF0YUFyZW5hU2V0dGxlVGltZUlu\r\n            Zm8SCgoCSUQYAiABKAUSDAoERGVzYxgDIAEoCRIXCg9TZXR0bGVTdGFydFRp\r\n            bWUYBCABKAUSFQoNU2V0dGxlRW5kVGltZRgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaSettleTimeInfo), ConfigDataArenaSettleTimeInfo.Parser, new string[4] { "ID", "Desc", "SettleStartTime", "SettleEndTime" }, null, null, null)
		}));
	}
}
