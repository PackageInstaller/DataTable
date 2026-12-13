using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattlePveHeroInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattlePveHeroInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVIZXJvSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ikwEKIENvbmZpZ0RhdGFHdWlsZEJhdHRsZVB2\r\n            ZUhlcm9JbmZvEgoKAklEGAIgASgFEg4KBldlaWdodBgDIAEoBRI7CghIZXJv\r\n            RGF0YRgEIAMoCzIpLkJsYWNrSmFjay5Db25maWdEYXRhLkd1aWxkQmF0dGxl\r\n            SGVyb0RhdGESFgoOQmF0dGxlQXNzaXN0SWQYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveHeroInfo), ConfigDataGuildBattlePveHeroInfo.Parser, new string[4] { "ID", "Weight", "HeroData", "BattleAssistId" }, null, null, null)
		}));
	}
}
