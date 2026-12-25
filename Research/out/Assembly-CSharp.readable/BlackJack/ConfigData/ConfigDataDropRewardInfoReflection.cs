using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDropRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDropRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhRHJvcFJld2FyZEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIqIBChhDb25maWdEYXRhRHJvcFJld2FyZEluZm8SCgoCSUQY\r\n            AiABKAUSMAoIRHJvcFR5cGUYAyABKA4yHi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5Ecm9wVHlwZRIzCgtEcm9wUmV3YXJkcxgEIAMoCzIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkl0ZW1JbmZvEhMKC0lzSGlkZUNvdW50GAUgASgIYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDropRewardInfo), ConfigDataDropRewardInfo.Parser, new string[4] { "ID", "DropType", "DropRewards", "IsHideCount" }, null, null, null)
		}));
	}
}
