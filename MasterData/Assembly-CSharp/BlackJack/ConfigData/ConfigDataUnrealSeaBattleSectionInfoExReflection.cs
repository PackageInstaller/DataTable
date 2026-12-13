using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaBattleSectionInfoExReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaBattleSectionInfoExReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVW5yZWFsU2VhQmF0dGxlU2VjdGlvbkluZm9FeC5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iUAomQ29uZmlnRGF0YVVucmVhbFNl\r\n            YUJhdHRsZVNlY3Rpb25JbmZvRXgSCgoCSUQYAiABKAUSDAoERGVzYxgDIAEo\r\n            CRIMCgRTaG93GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaBattleSectionInfoEx), ConfigDataUnrealSeaBattleSectionInfoEx.Parser, new string[3] { "ID", "Desc", "Show" }, null, null, null)
		}));
	}
}
