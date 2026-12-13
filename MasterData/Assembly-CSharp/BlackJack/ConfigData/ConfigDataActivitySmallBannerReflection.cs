using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivitySmallBannerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivitySmallBannerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQWN0aXZpdHlTbWFsbEJhbm5lci5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iTgodQ29uZmlnRGF0YUFjdGl2aXR5U21hbGxCYW5u\r\n            ZXISCgoCSUQYAiABKAUSDQoFSW1hZ2UYAyABKAkSEgoKQWN0aXZpdHlJZBgE\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivitySmallBanner), ConfigDataActivitySmallBanner.Parser, new string[3] { "ID", "Image", "ActivityId" }, null, null, null)
		}));
	}
}
