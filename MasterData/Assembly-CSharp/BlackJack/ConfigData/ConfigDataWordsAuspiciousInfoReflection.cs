using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWordsAuspiciousInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWordsAuspiciousInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhV29yZHNBdXNwaWNpb3VzSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iZQodQ29uZmlnRGF0YVdvcmRzQXVzcGljaW91c0lu\r\n            Zm8SCgoCSUQYAiABKAUSEgoKSXNGaWxsYWJsZRgDIAEoCBIQCghXb3JkSXRl\r\n            bRgEIAEoBRISCgpXb3JkU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWordsAuspiciousInfo), ConfigDataWordsAuspiciousInfo.Parser, new string[4] { "ID", "IsFillable", "WordItem", "WordStrKey" }, null, null, null)
		}));
	}
}
