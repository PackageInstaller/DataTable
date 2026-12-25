using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponEnhanceGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponEnhanceGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhRGl2aW5lV2VhcG9uRW5oYW5jZUdyb3VwSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ikQEKJkNvbmZpZ0RhdGFEaXZpbmVX\r\n            ZWFwb25FbmhhbmNlR3JvdXBJbmZvEgoKAklEGAIgASgFEkUKCUdyb3VwVHlw\r\n            ZRgDIAEoDjIyLkJsYWNrSmFjay5Db25maWdEYXRhLkRpdmluZVdlYXBvbkVu\r\n            aGFuY2VHcm91cFR5cGUSFAoMRW5oYW5jZVVuaXRzGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponEnhanceGroupInfo), ConfigDataDivineWeaponEnhanceGroupInfo.Parser, new string[3] { "ID", "GroupType", "EnhanceUnits" }, null, null, null)
		}));
	}
}
