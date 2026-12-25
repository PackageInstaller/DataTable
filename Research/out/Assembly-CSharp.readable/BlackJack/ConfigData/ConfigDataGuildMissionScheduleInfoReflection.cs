using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildMissionScheduleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildMissionScheduleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhR3VpbGRNaXNzaW9uU2NoZWR1bGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKKAQoiQ29uZmlnRGF0YUd1aWxkTWlzc2lv\r\n            blNjaGVkdWxlSW5mbxIKCgJJRBgCIAEoBRIUCgxXZWVrU3RhcnREYXkYAyAB\r\n            KAUSEQoJU3RhcnRUaW1lGAQgASgJEhUKDVRvdGFsRHVyYXRpb24YBSABKAUS\r\n            GAoQTWlzc2lvbkdyb3VwTGlzdBgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildMissionScheduleInfo), ConfigDataGuildMissionScheduleInfo.Parser, new string[5] { "ID", "WeekStartDay", "StartTime", "TotalDuration", "MissionGroupList" }, null, null, null)
		}));
	}
}
