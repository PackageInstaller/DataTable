using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelEventPoolChooseInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelEventPoolChooseInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhSG9tZVRyYXZlbEV2ZW50UG9vbENob29zZUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIqUBCidDb25maWdEYXRhSG9tZVRy\r\n            YXZlbEV2ZW50UG9vbENob29zZUluZm8SCgoCSUQYAiABKAUSDwoHTWluVGlt\r\n            ZRgDIAEoBRIPCgdNYXhUaW1lGAQgASgFEkwKFEV2ZW50UG9vbFByb2JhYmls\r\n            aXR5GAUgAygLMi4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXZlbnRQb29sUHJv\r\n            YmFiaWxpdHlJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelEventPoolChooseInfo), ConfigDataHomeTravelEventPoolChooseInfo.Parser, new string[4] { "ID", "MinTime", "MaxTime", "EventPoolProbability" }, null, null, null)
		}));
	}
}
