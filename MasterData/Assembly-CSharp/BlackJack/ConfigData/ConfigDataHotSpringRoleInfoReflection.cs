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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSG90U3ByaW5nUm9sZUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIqABChtDb25maWdEYXRhSG90U3ByaW5nUm9sZUluZm8S\n            CgoCSUQYAiABKAUSEgoKQ29uZmxpY3RJZBgDIAEoBRI1Cg5GZWVsaW5nUmV3\n            YXJkcxgEIAMoCzIdLkJsYWNrSmFjay5Db25maWdEYXRhLkludFBhaXISFgoO\n            Um9sZVNob3dJbmZvSUQYBSABKAUSEgoKV29yZFN0cktleRgGIAEoCWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHotSpringRoleInfo), ConfigDataHotSpringRoleInfo.Parser, new string[5] { "ID", "ConflictId", "FeelingRewards", "RoleShowInfoID", "WordStrKey" }, null, null, null)
		}));
	}
}
