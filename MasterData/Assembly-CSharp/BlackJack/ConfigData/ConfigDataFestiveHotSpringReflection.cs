using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveHotSpringReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveHotSpringReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhRmVzdGl2ZUhvdFNwcmluZy5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i4wEKGkNvbmZpZ0RhdGFGZXN0aXZlSG90U3ByaW5nEgoK\r\n            AklEGAIgASgFEhgKEE5lZWRGZXN0aXZlTGV2ZWwYAyABKAUSLwoIU3dpbUNo\r\n            YXIYBCADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0YS5JZDJDaGFyEhMKC1N3\r\n            aW1DaGFyTWF4GAUgASgFEi8KCFdhbGtDaGFyGAYgAygLMh0uQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuSWQyQ2hhchITCgtXYWxrQ2hhck1heBgHIAEoBRITCgtS\r\n            ZWZyZXNoVGltZRgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveHotSpring), ConfigDataFestiveHotSpring.Parser, new string[7] { "ID", "NeedFestiveLevel", "SwimChar", "SwimCharMax", "WalkChar", "WalkCharMax", "RefreshTime" }, null, null, null)
		}));
	}
}
