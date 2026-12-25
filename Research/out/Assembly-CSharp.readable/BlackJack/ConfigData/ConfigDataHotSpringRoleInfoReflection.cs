using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHotSpringRoleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHotSpringRoleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhSG90U3ByaW5nUm9sZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIqABChtDb25maWdEYXRhSG90U3ByaW5nUm9sZUluZm8S\r\n            CgoCSUQYAiABKAUSEgoKQ29uZmxpY3RJZBgDIAEoBRI1Cg5GZWVsaW5nUmV3\r\n            YXJkcxgEIAMoCzIdLkJsYWNrSmFjay5Db25maWdEYXRhLkludFBhaXISFgoO\r\n            Um9sZVNob3dJbmZvSUQYBSABKAUSEgoKV29yZFN0cktleRgGIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHotSpringRoleInfo), ConfigDataHotSpringRoleInfo.Parser, new string[5] { "ID", "ConflictId", "FeelingRewards", "RoleShowInfoID", "WordStrKey" }, null, null, null)
		}));
	}
}
