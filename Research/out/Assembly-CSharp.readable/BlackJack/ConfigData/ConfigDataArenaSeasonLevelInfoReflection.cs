using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaSeasonLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaSeasonLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQXJlbmFTZWFzb25MZXZlbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIr4BCh5Db25maWdEYXRhQXJlbmFTZWFzb25MZXZl\r\n            bEluZm8SCgoCSUQYAiABKAUSDQoFTGV2ZWwYAyABKAUSCwoDRXhwGAQgASgF\r\n            EhIKClJld2FyZERyb3AYBSABKAUSFAoMSGFzTWFwUmV3YXJkGAYgASgIEg4K\r\n            BlNlYXNvbhgHIAEoBRIMCgRJY29uGAggASgJEhMKC1RpdGxlU3RyS2V5GAkg\r\n            ASgJEhcKD0xldmVsVGV4dFN0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaSeasonLevelInfo), ConfigDataArenaSeasonLevelInfo.Parser, new string[9] { "ID", "Level", "Exp", "RewardDrop", "HasMapReward", "Season", "Icon", "TitleStrKey", "LevelTextStrKey" }, null, null, null)
		}));
	}
}
