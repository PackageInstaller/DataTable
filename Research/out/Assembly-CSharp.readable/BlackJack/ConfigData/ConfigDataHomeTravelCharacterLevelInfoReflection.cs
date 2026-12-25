using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCharacterLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCharacterLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhSG9tZVRyYXZlbENoYXJhY3RlckxldmVsSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iYgomQ29uZmlnRGF0YUhvbWVUcmF2\r\n            ZWxDaGFyYWN0ZXJMZXZlbEluZm8SCgoCSUQYAiABKAUSGAoQTmV4dExldmVs\r\n            TmVlZEV4cBgDIAEoBRISCgpUcmF2ZWxUaW1lGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCharacterLevelInfo), ConfigDataHomeTravelCharacterLevelInfo.Parser, new string[3] { "ID", "NextLevelNeedExp", "TravelTime" }, null, null, null)
		}));
	}
}
