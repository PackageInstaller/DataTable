using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoActivityConditionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoActivityConditionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhRmFCYW9BY3Rpdml0eUNvbmRpdGlvbkluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIpkBCiRDb25maWdEYXRhRmFCYW9BY3Rp\n            dml0eUNvbmRpdGlvbkluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJZBgD\n            IAEoBRJBCgxBY3Rpdml0eU1vZGUYBCABKA4yKy5CbGFja0phY2suQ29uZmln\n            RGF0YS5GYUJhb0FjdGl2aXR5TW9kZVR5cGUSDgoGUGFyYW1zGAUgAygFYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoActivityConditionInfo), ConfigDataFaBaoActivityConditionInfo.Parser, new string[4] { "ID", "ActivityId", "ActivityMode", "Params" }, null, null, null)
		}));
	}
}
