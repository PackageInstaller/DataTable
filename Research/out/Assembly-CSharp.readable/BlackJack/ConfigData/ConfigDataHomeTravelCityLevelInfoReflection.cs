using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCityLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCityLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSG9tZVRyYXZlbENpdHlMZXZlbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIoMECiFDb25maWdEYXRhSG9tZVRyYXZlbENp\r\n            dHlMZXZlbEluZm8SCgoCSUQYAiABKAUSDgoGQ2l0eUlkGAMgASgFEg0KBUxl\r\n            dmVsGAQgASgFEhgKEE5leHRMZXZlbE5lZWRFeHAYBSABKAUSGgoSRGFsZWdh\r\n            dGVDb3VudExpbWl0GAYgASgFEi8KB1Byb2R1Y3QYByADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIbChNQcm9kdWN0SW50ZXJ2YWxUaW1l\r\n            GAggASgFEjMKC0NvbnN1bWVGb29kGAkgAygLMh4uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuSXRlbUluZm8SHwoXQ29uc3VtZUZvb2RJbnRlcnZhbFRpbWUYCiAB\r\n            KAUSDwoHQ2l0eUV4cBgLIAEoBRIjChtDaXR5RGFsZWdhdGVFeHBJbnRlcnZh\r\n            bFRpbWUYDCABKAUSFAoMQ2hhcmFjdGVyRXhwGA0gASgFEiAKGENoYXJhY3Rl\r\n            ckV4cEludGVydmFsVGltZRgOIAEoBRIQCghQcm9kdWN0MhgPIAEoBRIcChRQ\r\n            cm9kdWN0MkludGVydmFsVGltZRgQIAEoBRIQCghQcm9kdWN0MxgRIAEoBRIY\r\n            ChBQcm9kdWN0M05lZWRUaW1lGBIgASgFEg8KB1ByZXZpZXcYEyABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCityLevelInfo), ConfigDataHomeTravelCityLevelInfo.Parser, new string[18]
			{
				"ID", "CityId", "Level", "NextLevelNeedExp", "DalegateCountLimit", "Product", "ProductIntervalTime", "ConsumeFood", "ConsumeFoodIntervalTime", "CityExp",
				"CityDalegateExpIntervalTime", "CharacterExp", "CharacterExpIntervalTime", "Product2", "Product2IntervalTime", "Product3", "Product3NeedTime", "Preview"
			}, null, null, null)
		}));
	}
}
