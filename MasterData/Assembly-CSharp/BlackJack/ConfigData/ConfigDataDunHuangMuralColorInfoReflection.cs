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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhRHVuSHVhbmdNdXJhbENvbG9ySW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iuQIKIENvbmZpZ0RhdGFEdW5IdWFuZ011cmFs\n            Q29sb3JJbmZvEgoKAklEGAIgASgFEkMKClJHQkluaXRpYWwYAyADKAsyLy5C\n            bGFja0phY2suQ29uZmlnRGF0YS5EdW5IdWFuZ1BhaW50Q29sb3JSR0JJbmZv\n            EkEKCFJHQkZpbmFsGAQgAygLMi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRHVu\n            SHVhbmdQYWludENvbG9yUkdCSW5mbxIUCgxBbHBoYUluaXRpYWwYBSABKAUS\n            EgoKQWxwaGFGaW5hbBgGIAEoBRISCgpVbmxvY2tJdGVtGAcgASgFEhEKCUZy\n            YW1lSWNvbhgIIAEoCRIXCg9Db2xvck5hbWVTdHJLZXkYCSABKAkSFwoPQ29s\n            b3JEZXNjU3RyS2V5GAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralColorInfo), ConfigDataDunHuangMuralColorInfo.Parser, new string[9] { "ID", "RGBInitial", "RGBFinal", "AlphaInitial", "AlphaFinal", "UnlockItem", "FrameIcon", "ColorNameStrKey", "ColorDescStrKey" }, null, null, null)
		}));
	}
}
