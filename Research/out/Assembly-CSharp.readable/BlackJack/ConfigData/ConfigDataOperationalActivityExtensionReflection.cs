using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationalActivityExtensionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationalActivityExtensionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhT3BlcmF0aW9uYWxBY3Rpdml0eUV4dGVuc2lvbi5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXQomQ29uZmlnRGF0YU9wZXJhdGlv\r\n            bmFsQWN0aXZpdHlFeHRlbnNpb24SCgoCSUQYAiABKAUSEQoJU3RyUGFyYW0x\r\n            GAMgASgJEhQKDFNob3dQbGF0Zm9ybRgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationalActivityExtension), ConfigDataOperationalActivityExtension.Parser, new string[3] { "ID", "StrParam1", "ShowPlatform" }, null, null, null)
		}));
	}
}
