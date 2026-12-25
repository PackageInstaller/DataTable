using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaDefendAchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaDefendAchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQXJlbmFEZWZlbmRBY2hpZXZlbWVudEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIq4BCiRDb25maWdEYXRhQXJlbmFEZWZl\r\n            bmRBY2hpZXZlbWVudEluZm8SCgoCSUQYAiABKAUSEAoIQmF0dGxlSWQYAyAB\r\n            KAUSGgoSRGVmZW5kU3VjY2Vzc1RpbWVzGAQgASgFEg4KBlJld2FyZBgFIAEo\r\n            BRIMCgROZXh0GAYgASgFEhMKC1RpdGxlU3RyS2V5GAcgASgJEhkKEURlc2Ny\r\n            aXB0aW9uU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaDefendAchievementInfo), ConfigDataArenaDefendAchievementInfo.Parser, new string[7] { "ID", "BattleId", "DefendSuccessTimes", "Reward", "Next", "TitleStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
