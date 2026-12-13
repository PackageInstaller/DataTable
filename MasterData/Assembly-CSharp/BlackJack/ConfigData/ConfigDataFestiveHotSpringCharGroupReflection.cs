using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveHotSpringCharGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveHotSpringCharGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhRmVzdGl2ZUhvdFNwcmluZ0NoYXJHcm91cC5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iUAojQ29uZmlnRGF0YUZlc3RpdmVIb3RT\r\n            cHJpbmdDaGFyR3JvdXASCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgAygFEg0K\r\n            BVJhZGlvGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveHotSpringCharGroup), ConfigDataFestiveHotSpringCharGroup.Parser, new string[3] { "ID", "CharId", "Radio" }, null, null, null)
		}));
	}
}
