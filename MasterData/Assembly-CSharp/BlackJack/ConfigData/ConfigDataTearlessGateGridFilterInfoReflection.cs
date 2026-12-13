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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhVGVhcmxlc3NHYXRlR3JpZEZpbHRlckluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIpwBCiRDb25maWdEYXRhVGVhcmxlc3NH\n            YXRlR3JpZEZpbHRlckluZm8SCgoCSUQYAiABKAUSRAoKRmlsdGVyVHlwZRgD\n            IAEoDjIwLkJsYWNrSmFjay5Db25maWdEYXRhLlRlYXJsZXNzR2F0ZUdyaWRG\n            aWx0ZXJUeXBlEgoKAlAxGAQgASgFEgoKAlAyGAUgASgFEgoKAlAzGAYgASgF\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateGridFilterInfo), ConfigDataTearlessGateGridFilterInfo.Parser, new string[5] { "ID", "FilterType", "P1", "P2", "P3" }, null, null, null)
		}));
	}
}
