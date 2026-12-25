using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDeviceSettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDeviceSettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRGV2aWNlU2V0dGluZy5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8igAEKF0NvbmZpZ0RhdGFEZXZpY2VTZXR0aW5nEgoKAklEGAIg\r\n            ASgFEgwKBE5hbWUYAyABKAkSEwoLRGV2aWNlTW9kZWwYBCABKAkSGwoTTWFy\r\n            Z2luRml4SG9yaXpvbnRhbBgFIAEoCBIZChFNYXJnaW5GaXhWZXJ0aWNhbBgG\r\n            IAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDeviceSetting), ConfigDataDeviceSetting.Parser, new string[5] { "ID", "Name", "DeviceModel", "MarginFixHorizontal", "MarginFixVertical" }, null, null, null)
		}));
	}
}
