using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointEventGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointEventGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhV2F5UG9pbnRFdmVudEdyb3VwSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iuwEKIENvbmZpZ0RhdGFXYXlQb2ludEV2ZW50\n            R3JvdXBJbmZvEgoKAklEGAIgASgFEgwKBE5hbWUYAyABKAkSDAoERGVzYxgE\n            IAEoCRIQCghFdmVudElkcxgFIAMoBRIXCg9SZWxlYXNlRXZlbnRJZHMYBiAD\n            KAUSFwoPVG90YWxUaW1lc0xpbWl0GAcgASgFEhcKD0RhaWx5VGltZXNMaW1p\n            dBgIIAEoBRISCgpBY3Rpdml0eUlkGAkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointEventGroupInfo), ConfigDataWayPointEventGroupInfo.Parser, new string[8] { "ID", "Name", "Desc", "EventIds", "ReleaseEventIds", "TotalTimesLimit", "DailyTimesLimit", "ActivityId" }, null, null, null)
		}));
	}
}
