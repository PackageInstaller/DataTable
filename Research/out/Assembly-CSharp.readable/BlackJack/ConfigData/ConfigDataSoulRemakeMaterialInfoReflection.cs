using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulRemakeMaterialInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulRemakeMaterialInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU291bFJlbWFrZU1hdGVyaWFsSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ingEKIENvbmZpZ0RhdGFTb3VsUmVtYWtlTWF0\r\n            ZXJpYWxJbmZvEgoKAklEGAIgASgFEjQKDE1hdGVyaWFsTGlzdBgDIAMoCzIe\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEjgKEFJlZGVmaW5lTWF0\r\n            ZXJpYWwYBCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mb2IG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulRemakeMaterialInfo), ConfigDataSoulRemakeMaterialInfo.Parser, new string[3] { "ID", "MaterialList", "RedefineMaterial" }, null, null, null)
		}));
	}
}
