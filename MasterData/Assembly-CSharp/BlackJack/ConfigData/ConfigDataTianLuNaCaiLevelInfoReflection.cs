using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianLuNaCaiLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianLuNaCaiLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVGlhbkx1TmFDYWlMZXZlbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkkKHkNvbmZpZ0RhdGFUaWFuTHVOYUNhaUxldmVs\r\n            SW5mbxIKCgJJRBgCIAEoBRILCgNFeHAYAyABKAUSDgoGQXR0YWNrGAQgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianLuNaCaiLevelInfo), ConfigDataTianLuNaCaiLevelInfo.Parser, new string[3] { "ID", "Exp", "Attack" }, null, null, null)
		}));
	}
}
