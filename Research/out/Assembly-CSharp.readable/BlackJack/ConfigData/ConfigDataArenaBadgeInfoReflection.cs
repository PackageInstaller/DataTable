using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaBadgeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaBadgeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQXJlbmFCYWRnZUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIm0KGENvbmZpZ0RhdGFBcmVuYUJhZGdlSW5mbxIKCgJJRBgC\r\n            IAEoBRIxCgxEaXNwbGF5Q29uZHMYAyADKAsyGy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Db25kcxISCgpOYW1lU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaBadgeInfo), ConfigDataArenaBadgeInfo.Parser, new string[3] { "ID", "DisplayConds", "NameStrKey" }, null, null, null)
		}));
	}
}
