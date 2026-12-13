using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataColorWeakInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataColorWeakInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ29sb3JXZWFrSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iSgoXQ29uZmlnRGF0YUNvbG9yV2Vha0luZm8SCgoCSUQYAiAB\r\n            KAUSEAoISWNvbk5hbWUYAyABKAkSEQoJU3VwZXJQYXRoGAQgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataColorWeakInfo), ConfigDataColorWeakInfo.Parser, new string[3] { "ID", "IconName", "SuperPath" }, null, null, null)
		}));
	}
}
