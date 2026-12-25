using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaRobotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaRobotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQXJlbmFSb2JvdEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIiYKGENvbmZpZ0RhdGFBcmVuYVJvYm90SW5mbxIKCgJJRBgC\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaRobotInfo), ConfigDataArenaRobotInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
