using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStorySumEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStorySumEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhU3RvcnlTdW1FbnRyeUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvImQKG0NvbmZpZ0RhdGFTdG9yeVN1bUVudHJ5SW5mbxIK\r\n            CgJJRBgCIAEoBRIOCgZEaXJJZHMYAyADKAUSEgoKTmFtZVN0cktleRgEIAEo\r\n            CRIVCg1UYWJOYW1lU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStorySumEntryInfo), ConfigDataStorySumEntryInfo.Parser, new string[4] { "ID", "DirIds", "NameStrKey", "TabNameStrKey" }, null, null, null)
		}));
	}
}
