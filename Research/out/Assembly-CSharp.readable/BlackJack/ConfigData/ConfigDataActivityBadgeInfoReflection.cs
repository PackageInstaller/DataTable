using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityBadgeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityBadgeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQWN0aXZpdHlCYWRnZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvInAKG0NvbmZpZ0RhdGFBY3Rpdml0eUJhZGdlSW5mbxIK\r\n            CgJJRBgCIAEoBRIxCgxEaXNwbGF5Q29uZHMYAyADKAsyGy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5Db25kcxISCgpOYW1lU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityBadgeInfo), ConfigDataActivityBadgeInfo.Parser, new string[3] { "ID", "DisplayConds", "NameStrKey" }, null, null, null)
		}));
	}
}
