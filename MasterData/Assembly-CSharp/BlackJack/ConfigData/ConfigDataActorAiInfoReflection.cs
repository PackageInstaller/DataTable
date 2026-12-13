using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorAiInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorAiInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhQWN0b3JBaUluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvInAKFUNvbmZpZ0RhdGFBY3RvckFpSW5mbxIKCgJJRBgCIAEoBRI2\r\n            CgZBaVR5cGUYAyABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5UZWFtTWVt\r\n            YmVyQUlUeXBlEhMKC0FpVHlwZVBhcmFtGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorAiInfo), ConfigDataActorAiInfo.Parser, new string[3] { "ID", "AiType", "AiTypeParam" }, null, null, null)
		}));
	}
}
