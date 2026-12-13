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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhSW5uZXJGb3JjZVJlZmluZWRDb3VudEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvImUKJENvbmZpZ0RhdGFJbm5lckZvcmNl\n            UmVmaW5lZENvdW50SW5mbxIKCgJJRBgCIAEoBRINCgVDb3VudBgDIAEoBRIO\n            CgZXZWlnaHQYBCABKAUSEgoKRGVzY1N0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceRefinedCountInfo), ConfigDataInnerForceRefinedCountInfo.Parser, new string[4] { "ID", "Count", "Weight", "DescStrKey" }, null, null, null)
		}));
	}
}
