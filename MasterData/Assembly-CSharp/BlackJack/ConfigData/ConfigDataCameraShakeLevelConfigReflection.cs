using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCameraShakeLevelConfigReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCameraShakeLevelConfigReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2FtZXJhU2hha2VMZXZlbENvbmZpZy5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iYwogQ29uZmlnRGF0YUNhbWVyYVNoYWtlTGV2\r\n            ZWxDb25maWcSCgoCSUQYAiABKAUSDwoHRGlzdHVyYhgDIAEoAhIQCghMaWZl\r\n            VGltZRgEIAEoAhIQCghJbmNsdWRlWhgFIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCameraShakeLevelConfig), ConfigDataCameraShakeLevelConfig.Parser, new string[4] { "ID", "Disturb", "LifeTime", "IncludeZ" }, null, null, null)
		}));
	}
}
