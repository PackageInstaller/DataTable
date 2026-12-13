using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWinCondAndDescReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWinCondAndDescReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhV2luQ29uZEFuZERlc2MucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIlYKGENvbmZpZ0RhdGFXaW5Db25kQW5kRGVzYxIKCgJJRBgC\r\n            IAEoBRIXCg9XaW5Db25kR3JvdXBJZHMYAyADKAUSFQoNV2luRGVzY1N0cktl\r\n            eRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWinCondAndDesc), ConfigDataWinCondAndDesc.Parser, new string[3] { "ID", "WinCondGroupIds", "WinDescStrKey" }, null, null, null)
		}));
	}
}
