using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataST_ENReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataST_ENReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChVDb25maWdEYXRhU1RfRU4ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRh\n            GhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3Rv\n            IiwKD0NvbmZpZ0RhdGFTVF9FThIKCgJJRBgCIAEoBRINCgVWYWx1ZRgDIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataST_EN), ConfigDataST_EN.Parser, new string[2] { "ID", "Value" }, null, null, null)
		}));
	}
}
