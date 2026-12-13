using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStrategyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStrategyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhU3RyYXRlZ3lJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byJlChZDb25maWdEYXRhU3RyYXRlZ3lJbmZvEgoKAklEGAIgASgF\n            EhIKClN0cmF0ZWdpZXMYAyADKAUSGAoQSXNVc2VTeXN0ZW1EYW5tdRgEIAEo\n            CBIRCglEYW5tdUxpc3QYBSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStrategyInfo), ConfigDataStrategyInfo.Parser, new string[4] { "ID", "Strategies", "IsUseSystemDanmu", "DanmuList" }, null, null, null)
		}));
	}
}
