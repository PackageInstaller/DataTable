using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerWayPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerWayPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2xpbWJUb3dlcldheVBvaW50SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iuQEKIENvbmZpZ0RhdGFDbGltYlRvd2VyV2F5\r\n            UG9pbnRJbmZvEgoKAklEGAIgASgFEgwKBERlc2MYAyABKAkSFAoMTGlua2Vk\r\n            UG9pbnRzGAQgAygFEhEKCUV2ZW50TGlzdBgFIAMoBRIWCg5FdmVudFJhdGlv\r\n            TGlzdBgGIAMoBRIOCgZFbmVyZ3kYByABKAUSDAoEQXJlYRgIIAEoBRINCgVM\r\n            ZXZlbBgJIAEoBRINCgVQbGllcxgKIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerWayPointInfo), ConfigDataClimbTowerWayPointInfo.Parser, new string[9] { "ID", "Desc", "LinkedPoints", "EventList", "EventRatioList", "Energy", "Area", "Level", "Plies" }, null, null, null)
		}));
	}
}
