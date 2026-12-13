using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCollectionBadgeRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCollectionBadgeRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ29sbGVjdGlvbkJhZGdlUnVsZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvImgKIUNvbmZpZ0RhdGFDb2xsZWN0aW9uQmFk\r\n            Z2VSdWxlSW5mbxIKCgJJRBgCIAEoBRI3CgxNaXNzaW9uVHlwZXMYAyADKA4y\r\n            IS5CbGFja0phY2suQ29uZmlnRGF0YS5NaXNzaW9uVHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionBadgeRuleInfo), ConfigDataCollectionBadgeRuleInfo.Parser, new string[2] { "ID", "MissionTypes" }, null, null, null)
		}));
	}
}
