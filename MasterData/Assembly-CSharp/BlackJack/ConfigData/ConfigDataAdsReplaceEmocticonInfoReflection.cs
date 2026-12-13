using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAdsReplaceEmocticonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAdsReplaceEmocticonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQWRzUmVwbGFjZUVtb2N0aWNvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkoKIUNvbmZpZ0RhdGFBZHNSZXBsYWNlRW1v\r\n            Y3RpY29uSW5mbxIKCgJJRBgCIAEoBRILCgNTcmMYAyABKAkSDAoERGVzdBgE\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAdsReplaceEmocticonInfo), ConfigDataAdsReplaceEmocticonInfo.Parser, new string[3] { "ID", "Src", "Dest" }, null, null, null)
		}));
	}
}
