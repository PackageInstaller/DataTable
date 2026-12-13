using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPlayerLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPlayerLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhUGxheWVyTGV2ZWxJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJ1ChlDb25maWdEYXRhUGxheWVyTGV2ZWxJbmZvEgoKAklE\r\n            GAIgASgFEgsKA0V4cBgDIAEoBRIOCgZFbmVyZ3kYBCABKAUSFQoNRW5lcmd5\r\n            TGltaXRlZBgFIAEoBRIYChBFbmVyZ3lCb3hMaW1pdGVkGAYgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPlayerLevelInfo), ConfigDataPlayerLevelInfo.Parser, new string[5] { "ID", "Exp", "Energy", "EnergyLimited", "EnergyBoxLimited" }, null, null, null)
		}));
	}
}
