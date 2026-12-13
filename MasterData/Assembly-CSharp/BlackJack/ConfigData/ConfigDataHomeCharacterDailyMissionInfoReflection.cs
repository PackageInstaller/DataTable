using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeCharacterDailyMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeCharacterDailyMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhSG9tZUNoYXJhY3RlckRhaWx5TWlzc2lvbkluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpUBCidDb25maWdEYXRhSG9tZUNo\r\n            YXJhY3RlckRhaWx5TWlzc2lvbkluZm8SCgoCSUQYAiABKAUSEgoKSXNSZXBl\r\n            YXRlZBgDIAEoCBI9ChBVbmxvY2tDb25kaXRpb25zGAQgAygLMiMuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxILCgNFeHAYBSABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeCharacterDailyMissionInfo), ConfigDataHomeCharacterDailyMissionInfo.Parser, new string[4] { "ID", "IsRepeated", "UnlockConditions", "Exp" }, null, null, null)
		}));
	}
}
