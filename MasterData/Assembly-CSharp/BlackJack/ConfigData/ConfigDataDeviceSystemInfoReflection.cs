using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDeviceSystemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDeviceSystemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhRGV2aWNlU3lzdGVtSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ihQEKGkNvbmZpZ0RhdGFEZXZpY2VTeXN0ZW1JbmZvEgoK\r\n            AklEGAIgASgFEhcKD0dwdU5hbWVNYXRjaFN0chgDIAEoCRJCChFEZXZpY2VS\r\n            YXRpbmdMZXZlbBgEIAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRhLkRldmlj\r\n            ZVJhdGluZ0xldmVsYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDeviceSystemInfo), ConfigDataDeviceSystemInfo.Parser, new string[3] { "ID", "GpuNameMatchStr", "DeviceRatingLevel" }, null, null, null)
		}));
	}
}
