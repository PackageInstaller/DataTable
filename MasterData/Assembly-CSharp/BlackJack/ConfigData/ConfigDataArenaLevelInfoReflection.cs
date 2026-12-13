using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQXJlbmFMZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvItIBChhDb25maWdEYXRhQXJlbmFMZXZlbEluZm8SCgoCSUQY\r\n            AiABKAUSFQoNVXBncmFkZVBvaW50cxgDIAEoBRIWCg5MZXZlbE1heFBvaW50\r\n            cxgEIAEoBRIXCg9Eb3duZ3JhZGVQb2ludHMYBSABKAUSIQoZTGV2ZWxSZXdh\r\n            cmRNYWlsVGVtcGxhdGVJZBgGIAEoBRIdChVEZWNyZWFzZVBvaW50c1Blcldl\r\n            ZWsYByABKAUSDAoESWNvbhgIIAEoCRISCgpOYW1lU3RyS2V5GAkgASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaLevelInfo), ConfigDataArenaLevelInfo.Parser, new string[8] { "ID", "UpgradePoints", "LevelMaxPoints", "DowngradePoints", "LevelRewardMailTemplateId", "DecreasePointsPerWeek", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
