using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataIosDeviceSystemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataIosDeviceSystemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhSW9zRGV2aWNlU3lzdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ihAEKHUNvbmZpZ0RhdGFJb3NEZXZpY2VTeXN0ZW1J\r\n            bmZvEgoKAklEGAIgASgFEhMKC0RldmljZU1vZGVsGAMgASgJEkIKEURldmlj\r\n            ZVJhdGluZ0xldmVsGAQgASgOMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRGV2\r\n            aWNlUmF0aW5nTGV2ZWxiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataIosDeviceSystemInfo), ConfigDataIosDeviceSystemInfo.Parser, new string[3] { "ID", "DeviceModel", "DeviceRatingLevel" }, null, null, null)
		}));
	}
}
