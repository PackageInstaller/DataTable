using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaOpponentPointZoneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaOpponentPointZoneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQXJlbmFPcHBvbmVudFBvaW50Wm9uZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIr0BCiRDb25maWdEYXRhQXJlbmFPcHBv\r\n            bmVudFBvaW50Wm9uZUluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIN\r\n            CgVJbmRleBgEIAEoBRISCgpNaW5QZXJjZW50GAUgASgFEhIKCk1heFBlcmNl\r\n            bnQYBiABKAUSFAoMVmljdG9yeVBvaW50GAcgASgFEhYKDk1pbkJhdHRsZVBv\r\n            d2VyGAggASgFEhYKDk1heEJhdHRsZVBvd2VyGAkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaOpponentPointZoneInfo), ConfigDataArenaOpponentPointZoneInfo.Parser, new string[8] { "ID", "Name", "Index", "MinPercent", "MaxPercent", "VictoryPoint", "MinBattlePower", "MaxBattlePower" }, null, null, null)
		}));
	}
}
