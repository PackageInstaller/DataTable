using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQ2xpbWJUb3dlckV2ZW50SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ingMKHUNvbmZpZ0RhdGFDbGltYlRvd2VyRXZlbnRJ\r\n            bmZvEgoKAklEGAIgASgFEjwKCUV2ZW50VHlwZRgDIAEoDjIpLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNsaW1iVG93ZXJFdmVudFR5cGUSDwoHRXZlbnRJZBgE\r\n            IAEoBRITCgtQb3N0RXZlbnRJZBgFIAEoBRI5CgtDaG9vc2VDb25kcxgGIAMo\r\n            CzIkLkJsYWNrSmFjay5Db25maWdEYXRhLkNob29zZUNvbmRJbmZvEhYKDklz\r\n            SGlkZVdheVBvaW50GAcgASgIEg8KB1BvcEljb24YCCABKAkSQQoOV2F5UG9p\r\n            bnRFZmZlY3QYCSABKA4yKS5CbGFja0phY2suQ29uZmlnRGF0YS5DbGltYlRv\r\n            d2VyRXZlbnRTaG93EhQKDFdheVBvaW50SWNvbhgKIAEoCRIXCg9IYXJkTXlz\r\n            dGVyeVNob3cYCyABKAUSGwoTV2F5UG9pbnRUaXRsZVN0cktleRgMIAEoCRIa\r\n            ChJXYXlQb2ludFRleHRTdHJLZXkYDSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerEventInfo), ConfigDataClimbTowerEventInfo.Parser, new string[12]
			{
				"ID", "EventType", "EventId", "PostEventId", "ChooseConds", "IsHideWayPoint", "PopIcon", "WayPointEffect", "WayPointIcon", "HardMysteryShow",
				"WayPointTitleStrKey", "WayPointTextStrKey"
			}, null, null, null)
		}));
	}
}
