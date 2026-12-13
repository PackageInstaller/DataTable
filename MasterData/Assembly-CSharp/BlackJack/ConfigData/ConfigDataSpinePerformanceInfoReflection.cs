using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpinePerformanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpinePerformanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU3BpbmVQZXJmb3JtYW5jZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImoKHkNvbmZpZ0RhdGFTcGluZVBlcmZvcm1hbmNl\r\n            SW5mbxIKCgJJRBgCIAEoBRIMCgROYW1lGAMgASgJEgwKBFdvcmQYBCABKAkS\r\n            EQoJQW5pbWF0aW9uGAUgASgJEg0KBVZvaWNlGAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpinePerformanceInfo), ConfigDataSpinePerformanceInfo.Parser, new string[5] { "ID", "Name", "Word", "Animation", "Voice" }, null, null, null)
		}));
	}
}
