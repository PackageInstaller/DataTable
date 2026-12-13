using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDunHuangMuralRegionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDunHuangMuralRegionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhRHVuSHVhbmdNdXJhbFJlZ2lvbkluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIm0KIUNvbmZpZ0RhdGFEdW5IdWFuZ011cmFs\n            UmVnaW9uSW5mbxIKCgJJRBgCIAEoBRITCgtCZWxvbmdQYWludBgDIAEoBRIS\n            CgpEZWZhdWx0UkdCGAQgAygFEhMKC1ByZWZhYkxhYmVsGAUgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralRegionInfo), ConfigDataDunHuangMuralRegionInfo.Parser, new string[4] { "ID", "BelongPaint", "DefaultRGB", "PrefabLabel" }, null, null, null)
		}));
	}
}
