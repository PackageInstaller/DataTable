using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCityDailyEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCityDailyEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhSG9tZVRyYXZlbENpdHlEYWlseUV2ZW50SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iogEKJkNvbmZpZ0RhdGFIb21lVHJh\r\n            dmVsQ2l0eURhaWx5RXZlbnRJbmZvEgoKAklEGAIgASgFEg4KBkNpdHlJZBgD\r\n            IAEoBRIMCgRXZWVrGAQgASgFEj0KCkRhaWx5RXZlbnQYBSABKA4yKS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5Ib21lVHJhdmVsRXZlbnRUeXBlEg8KB05hbWVM\r\n            b2MYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCityDailyEventInfo), ConfigDataHomeTravelCityDailyEventInfo.Parser, new string[5] { "ID", "CityId", "Week", "DailyEvent", "NameLoc" }, null, null, null)
		}));
	}
}
