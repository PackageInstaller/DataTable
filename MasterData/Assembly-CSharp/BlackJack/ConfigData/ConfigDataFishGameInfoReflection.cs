using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhRmlzaEdhbWVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLyAQoWQ29uZmlnRGF0YUZpc2hHYW1lSW5mbxIKCgJJRBgCIAEo\r\n            BRIXCg9Jbml0R3JvdXBJbmZvSWQYAyADKAUSEgoKTW92ZUhlaWdodBgEIAEo\r\n            BRIRCglPcmlnaW5WYWwYBSABKAUSEgoKQ2xpY2tTcGVlZBgGIAEoBRIQCghB\r\n            ZGRTcGVlZBgHIAEoBRISCgpNaW51c1NwZWVkGAggASgFEhAKCE1heFNwZWVk\r\n            GAkgASgFEhAKCFRhc2tMaXN0GAogAygFEhkKEVJlYm91bmRDaGVja1NwZWVk\r\n            GAsgASgFEhMKC1JlYm91bmRSYXRlGAwgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishGameInfo), ConfigDataFishGameInfo.Parser, new string[11]
			{
				"ID", "InitGroupInfoId", "MoveHeight", "OriginVal", "ClickSpeed", "AddSpeed", "MinusSpeed", "MaxSpeed", "TaskList", "ReboundCheckSpeed",
				"ReboundRate"
			}, null, null, null)
		}));
	}
}
