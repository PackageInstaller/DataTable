using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbkxldmVsSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iqgIKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEj8KCUxldmVsVHlwZRgDIAEoDjIsLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkdEVHJpYnVsYXRpb25MZXZlbFR5cGUSEgoK\n            UHJlTGV2ZWxJRBgEIAEoBRISCgpTdGFydFdlZWtzGAUgASgFEhQKDE1hcER1\n            bW15TmFtZRgGIAEoCRIcChRSZXNpZGVudENvbXBlbnNhdGlvbhgHIAMoBRIS\n            CgpTY2FsZVBhcmFtGAggAygFEhAKCE1hcEluZGV4GAkgASgFEhoKEkxlYWRl\n            ckZvcm1hdGlvblBvcxgKIAEoBRIbChNUREpvdXJuZXlOYW1lU3RyS2V5GAsg\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationLevelInfo), ConfigDataGDTribulationLevelInfo.Parser, new string[10] { "ID", "LevelType", "PreLevelID", "StartWeeks", "MapDummyName", "ResidentCompensation", "ScaleParam", "MapIndex", "LeaderFormationPos", "TDJourneyNameStrKey" }, null, null, null)
		}));
	}
}
