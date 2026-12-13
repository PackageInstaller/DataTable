using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhR0RUcmlidWxhdGlvbkNoYWxsZW5nZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIqMBCiRDb25maWdEYXRhR0RUcmlidWxh\r\n            dGlvbkNoYWxsZW5nZUluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJZBgD\r\n            IAEoBRIQCghKb2luRGF5cxgEIAEoBRITCgtKb2luTGV2ZWxJZBgFIAEoBRI0\r\n            CgdSZXdhcmRzGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR0RDUmV3\r\n            YXJkSXRlbWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationChallengeInfo), ConfigDataGDTribulationChallengeInfo.Parser, new string[5] { "ID", "ActivityId", "JoinDays", "JoinLevelId", "Rewards" }, null, null, null)
		}));
	}
}
