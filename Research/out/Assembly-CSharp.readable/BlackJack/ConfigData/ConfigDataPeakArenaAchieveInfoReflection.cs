using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaAchieveInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaAchieveInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUGVha0FyZW5hQWNoaWV2ZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIpEBCh5Db25maWdEYXRhUGVha0FyZW5hQWNoaWV2\r\n            ZUluZm8SCgoCSUQYAiABKAUSGAoQUmVsYXRlZE1pc3Npb25JZBgDIAEoBRIR\r\n            CglTdGFydFRpbWUYBCABKAkSDwoHRW5kVGltZRgFIAEoCRINCgVUYWdJZBgG\r\n            IAEoBRIWCg5EZXNjcmlwdFN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaAchieveInfo), ConfigDataPeakArenaAchieveInfo.Parser, new string[6] { "ID", "RelatedMissionId", "StartTime", "EndTime", "TagId", "DescriptStrKey" }, null, null, null)
		}));
	}
}
