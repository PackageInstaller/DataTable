using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhR3VpbGRCYXR0bGVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKQAwoZQ29uZmlnRGF0YUd1aWxkQmF0dGxlSW5mbxIKCgJJ\r\n            RBgCIAEoBRIQCghTZWFzb25JZBgDIAEoBRIUCgxTdHJTdGFydFRpbWUYBCAB\r\n            KAkSFAoMU1NGaW5pc2hUaW1lGAUgASgFEhgKEFNTQXBwbHlTdGFydFRpbWUY\r\n            BiABKAUSGQoRU1NBcHBseUZpbmlzaFRpbWUYByABKAUSGAoQU1NNYXRjaFN0\r\n            YXJ0VGltZRgIIAEoBRIZChFTU0RlcGxveVN0YXJ0VGltZRgJIAEoBRIaChJT\r\n            U0RlcGxveUZpbmlzaFRpbWUYCiABKAUSGgoSU1NCYXR0bGUxU3RhcnRUaW1l\r\n            GAsgASgFEhoKElNTQmF0dGxlMlN0YXJ0VGltZRgMIAEoBRIaChJTU0JhdHRs\r\n            ZTNTdGFydFRpbWUYDSABKAUSGgoSU1NCYXR0bGU0U3RhcnRUaW1lGA4gASgF\r\n            EhoKElNTQmFsYW5jZVN0YXJ0VGltZRgPIAEoBRIXCg9IZXJvTGV2ZWxEZWJ1\r\n            ZmYYECADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleInfo), ConfigDataGuildBattleInfo.Parser, new string[15]
			{
				"ID", "SeasonId", "StrStartTime", "SSFinishTime", "SSApplyStartTime", "SSApplyFinishTime", "SSMatchStartTime", "SSDeployStartTime", "SSDeployFinishTime", "SSBattle1StartTime",
				"SSBattle2StartTime", "SSBattle3StartTime", "SSBattle4StartTime", "SSBalanceStartTime", "HeroLevelDebuff"
			}, null, null, null)
		}));
	}
}
