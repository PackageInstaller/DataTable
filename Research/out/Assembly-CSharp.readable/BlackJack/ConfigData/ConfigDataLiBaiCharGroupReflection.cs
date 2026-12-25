using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataLiBaiCharGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataLiBaiCharGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhTGlCYWlDaGFyR3JvdXAucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIlMKGENvbmZpZ0RhdGFMaUJhaUNoYXJHcm91cBIKCgJJRBgC\r\n            IAEoBRIOCgZDaGFySWQYAyADKAUSDQoFUmFkaW8YBCABKAkSDAoEVGltZRgF\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataLiBaiCharGroup), ConfigDataLiBaiCharGroup.Parser, new string[4] { "ID", "CharId", "Radio", "Time" }, null, null, null)
		}));
	}
}
