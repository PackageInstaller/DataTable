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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhRmVzdGl2ZUhvdFNwcmluZy5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i4wEKGkNvbmZpZ0RhdGFGZXN0aXZlSG90U3ByaW5nEgoK\n            AklEGAIgASgFEhgKEE5lZWRGZXN0aXZlTGV2ZWwYAyABKAUSLwoIU3dpbUNo\n            YXIYBCADKAsyHS5CbGFja0phY2suQ29uZmlnRGF0YS5JZDJDaGFyEhMKC1N3\n            aW1DaGFyTWF4GAUgASgFEi8KCFdhbGtDaGFyGAYgAygLMh0uQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuSWQyQ2hhchITCgtXYWxrQ2hhck1heBgHIAEoBRITCgtS\n            ZWZyZXNoVGltZRgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveHotSpring), ConfigDataFestiveHotSpring.Parser, new string[7] { "ID", "NeedFestiveLevel", "SwimChar", "SwimCharMax", "WalkChar", "WalkCharMax", "RefreshTime" }, null, null, null)
		}));
	}
}
