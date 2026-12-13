using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointSpecialShowReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointSpecialShowReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhV2F5UG9pbnRTcGVjaWFsU2hvdy5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iqgEKHUNvbmZpZ0RhdGFXYXlQb2ludFNwZWNpYWxT\n            aG93EgoKAklEGAIgASgFEhQKDENpdHlFZmZlY3RJZBgDIAEoBRIdChVDaXR5\n            RWZmZWN0U21hbGxIZWlnaHQYBCABKAUSGwoTQ2l0eUVmZmVjdEJpZ0hlaWdo\n            dBgFIAEoBRIWCg5TbWFsbFN0YXRlTmFtZRgGIAEoCRITCgtCaWdDaXR5TmFt\n            ZRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointSpecialShow), ConfigDataWayPointSpecialShow.Parser, new string[6] { "ID", "CityEffectId", "CityEffectSmallHeight", "CityEffectBigHeight", "SmallStateName", "BigCityName" }, null, null, null)
		}));
	}
}
