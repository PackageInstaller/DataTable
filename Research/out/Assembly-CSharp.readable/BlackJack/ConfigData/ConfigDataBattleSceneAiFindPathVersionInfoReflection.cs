using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneAiFindPathVersionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneAiFindPathVersionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQmF0dGxlU2NlbmVBaUZpbmRQYXRoVmVyc2lvbkluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIlMKKkNvbmZpZ0RhdGFCYXR0\r\n            bGVTY2VuZUFpRmluZFBhdGhWZXJzaW9uSW5mbxIKCgJJRBgCIAEoBRIZChFB\r\n            aUZpbmRQYXRoVmVyc2lvbhgDIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneAiFindPathVersionInfo), ConfigDataBattleSceneAiFindPathVersionInfo.Parser, new string[2] { "ID", "AiFindPathVersion" }, null, null, null)
		}));
	}
}
