using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataST_CNReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataST_CNReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVDb25maWdEYXRhU1RfQ04ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRh\r\n            GhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3Rv\r\n            IiwKD0NvbmZpZ0RhdGFTVF9DThIKCgJJRBgCIAEoBRINCgVWYWx1ZRgDIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataST_CN), ConfigDataST_CN.Parser, new string[2] { "ID", "Value" }, null, null, null)
		}));
	}
}
