using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateGridFilterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateGridFilterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGVhcmxlc3NHYXRlR3JpZEZpbHRlckluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIpwBCiRDb25maWdEYXRhVGVhcmxlc3NH\r\n            YXRlR3JpZEZpbHRlckluZm8SCgoCSUQYAiABKAUSRAoKRmlsdGVyVHlwZRgD\r\n            IAEoDjIwLkJsYWNrSmFjay5Db25maWdEYXRhLlRlYXJsZXNzR2F0ZUdyaWRG\r\n            aWx0ZXJUeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgFEgoKAlAzGAYgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateGridFilterInfo), ConfigDataTearlessGateGridFilterInfo.Parser, new string[5] { "ID", "FilterType", "P1", "P2", "P3" }, null, null, null)
		}));
	}
}
