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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbkxldmVsSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iqgIKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\r\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEj8KCUxldmVsVHlwZRgDIAEoDjIsLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkdEVHJpYnVsYXRpb25MZXZlbFR5cGUSEgoK\r\n            UHJlTGV2ZWxJRBgEIAEoBRISCgpTdGFydFdlZWtzGAUgASgFEhQKDE1hcER1\r\n            bW15TmFtZRgGIAEoCRIcChRSZXNpZGVudENvbXBlbnNhdGlvbhgHIAMoBRIS\r\n            CgpTY2FsZVBhcmFtGAggAygFEhAKCE1hcEluZGV4GAkgASgFEhoKEkxlYWRl\r\n            ckZvcm1hdGlvblBvcxgKIAEoBRIbChNUREpvdXJuZXlOYW1lU3RyS2V5GAsg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationLevelInfo), ConfigDataGDTribulationLevelInfo.Parser, new string[10] { "ID", "LevelType", "PreLevelID", "StartWeeks", "MapDummyName", "ResidentCompensation", "ScaleParam", "MapIndex", "LeaderFormationPos", "TDJourneyNameStrKey" }, null, null, null)
		}));
	}
}
