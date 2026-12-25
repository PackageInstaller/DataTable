using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSecretsCycleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSecretsCycleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU2VjcmV0c0N5Y2xlSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ibwoaQ29uZmlnRGF0YVNlY3JldHNDeWNsZUluZm8SCgoC\r\n            SUQYAiABKAUSMwoEVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlNlY3JldHNDb3B5VHlwZRIQCghJbnRlcnZhbBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSecretsCycleInfo), ConfigDataSecretsCycleInfo.Parser, new string[3] { "ID", "Type", "Interval" }, null, null, null)
		}));
	}
}
