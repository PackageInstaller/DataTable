using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectCityLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectCityLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhU2VsZkJ1aWxkU2VjdENpdHlMZXZlbEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIukCCiRDb25maWdEYXRhU2VsZkJ1aWxk\n            U2VjdENpdHlMZXZlbEluZm8SCgoCSUQYAiABKAUSDgoGQ2l0eUlkGAMgASgF\n            Eg0KBUxldmVsGAQgASgFEhAKCE1heEFjdG9yGAUgASgFEhQKDE1heE9yZ2Fu\n            Q29zdBgGIAEoBRI4CghTdHJhdGVneRgHIAMoCzImLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkFzc2lzdFRhcmdldEluZm8SPwoPTWFqb3JDaXR5QXNzaXN0GAgg\n            AygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQXNzaXN0VGFyZ2V0SW5mbxIY\n            ChBNYWpvckNpdHlUcmlnZ2VyGAkgAygFEhoKElVubG9ja1N0cmF0ZWd5TGlz\n            dBgKIAMoBRIaChJNYWluSGFsbFByZWZhYlBhdGgYCyABKAkSIQoZTWFqb3JD\n            aXR5RWZmZWN0RGVzY1N0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectCityLevelInfo), ConfigDataSelfBuildSectCityLevelInfo.Parser, new string[11]
			{
				"ID", "CityId", "Level", "MaxActor", "MaxOrganCost", "Strategy", "MajorCityAssist", "MajorCityTrigger", "UnlockStrategyList", "MainHallPrefabPath",
				"MajorCityEffectDescStrKey"
			}, null, null, null)
		}));
	}
}
