using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAdsReplaceNumberInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAdsReplaceNumberInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQWRzUmVwbGFjZU51bWJlckluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkcKHkNvbmZpZ0RhdGFBZHNSZXBsYWNlTnVtYmVy\r\n            SW5mbxIKCgJJRBgCIAEoBRILCgNTcmMYAyABKAkSDAoERGVzdBgEIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAdsReplaceNumberInfo), ConfigDataAdsReplaceNumberInfo.Parser, new string[3] { "ID", "Src", "Dest" }, null, null, null)
		}));
	}
}
