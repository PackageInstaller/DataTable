using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSystemPushInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSystemPushInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhU3lzdGVtUHVzaEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpABChhDb25maWdEYXRhU3lzdGVtUHVzaEluZm8SCgoCSUQY\r\n            AiABKAUSPAoOU3lzdGVtUHVzaFR5cGUYAyABKA4yJC5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5TeXN0ZW1QdXNoVHlwZRITCgtUaXRsZVN0cktleRgEIAEoCRIV\r\n            Cg1Db250ZW50U3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSystemPushInfo), ConfigDataSystemPushInfo.Parser, new string[4] { "ID", "SystemPushType", "TitleStrKey", "ContentStrKey" }, null, null, null)
		}));
	}
}
