using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaLineExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaLineExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVW5yZWFsU2VhTGluZUV4dEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImkKHkNvbmZpZ0RhdGFVbnJlYWxTZWFMaW5lRXh0\r\n            SW5mbxIKCgJJRBgCIAEoBRI7CgxMaW5lU2VjdGlvbnMYAyADKAsyJS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5MaW5lU2VjdGlvbkluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaLineExtInfo), ConfigDataUnrealSeaLineExtInfo.Parser, new string[2] { "ID", "LineSections" }, null, null, null)
		}));
	}
}
