using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceRefinedCountInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceRefinedCountInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRDb3VudEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvImUKJENvbmZpZ0RhdGFJbm5lckZvcmNl\r\n            UmVmaW5lZENvdW50SW5mbxIKCgJJRBgCIAEoBRINCgVDb3VudBgDIAEoBRIO\r\n            CgZXZWlnaHQYBCABKAUSEgoKRGVzY1N0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedCountInfo), ConfigDataInnerForceRefinedCountInfo.Parser, new string[4] { "ID", "Count", "Weight", "DescStrKey" }, null, null, null)
		}));
	}
}
