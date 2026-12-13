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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhR3VpbGRCYXR0bGVJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKQAwoZQ29uZmlnRGF0YUd1aWxkQmF0dGxlSW5mbxIKCgJJ\n            RBgCIAEoBRIQCghTZWFzb25JZBgDIAEoBRIUCgxTdHJTdGFydFRpbWUYBCAB\n            KAkSFAoMU1NGaW5pc2hUaW1lGAUgASgFEhgKEFNTQXBwbHlTdGFydFRpbWUY\n            BiABKAUSGQoRU1NBcHBseUZpbmlzaFRpbWUYByABKAUSGAoQU1NNYXRjaFN0\n            YXJ0VGltZRgIIAEoBRIZChFTU0RlcGxveVN0YXJ0VGltZRgJIAEoBRIaChJT\n            U0RlcGxveUZpbmlzaFRpbWUYCiABKAUSGgoSU1NCYXR0bGUxU3RhcnRUaW1l\n            GAsgASgFEhoKElNTQmF0dGxlMlN0YXJ0VGltZRgMIAEoBRIaChJTU0JhdHRs\n            ZTNTdGFydFRpbWUYDSABKAUSGgoSU1NCYXR0bGU0U3RhcnRUaW1lGA4gASgF\n            EhoKElNTQmFsYW5jZVN0YXJ0VGltZRgPIAEoBRIXCg9IZXJvTGV2ZWxEZWJ1\n            ZmYYECADKAViBnByb3RvMw=="), new FileDescriptor[2]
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
