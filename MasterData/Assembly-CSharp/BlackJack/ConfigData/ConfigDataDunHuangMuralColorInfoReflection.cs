using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDunHuangMuralColorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDunHuangMuralColorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRHVuSHVhbmdNdXJhbENvbG9ySW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iuQIKIENvbmZpZ0RhdGFEdW5IdWFuZ011cmFs\r\n            Q29sb3JJbmZvEgoKAklEGAIgASgFEkMKClJHQkluaXRpYWwYAyADKAsyLy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5EdW5IdWFuZ1BhaW50Q29sb3JSR0JJbmZv\r\n            EkEKCFJHQkZpbmFsGAQgAygLMi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRHVu\r\n            SHVhbmdQYWludENvbG9yUkdCSW5mbxIUCgxBbHBoYUluaXRpYWwYBSABKAUS\r\n            EgoKQWxwaGFGaW5hbBgGIAEoBRISCgpVbmxvY2tJdGVtGAcgASgFEhEKCUZy\r\n            YW1lSWNvbhgIIAEoCRIXCg9Db2xvck5hbWVTdHJLZXkYCSABKAkSFwoPQ29s\r\n            b3JEZXNjU3RyS2V5GAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralColorInfo), ConfigDataDunHuangMuralColorInfo.Parser, new string[9] { "ID", "RGBInitial", "RGBFinal", "AlphaInitial", "AlphaFinal", "UnlockItem", "FrameIcon", "ColorNameStrKey", "ColorDescStrKey" }, null, null, null)
		}));
	}
}
