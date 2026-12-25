using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneActionSkipCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneActionSkipCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQmF0dGxlU2NlbmVBY3Rpb25Ta2lwQ29uZEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsEBCidDb25maWdEYXRhQmF0dGxl\r\n            U2NlbmVBY3Rpb25Ta2lwQ29uZEluZm8SCgoCSUQYAiABKAUSWgodQmF0dGxl\r\n            U2NlbmVBY3Rpb25Ta2lwQ29uZFR5cGUYAyABKA4yMy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5CYXR0bGVTY2VuZUFjdGlvblNraXBDb25kVHlwZRIOCgZQYXJh\r\n            bTEYBCABKAUSDgoGUGFyYW0yGAUgAygFEg4KBlBhcmFtMxgGIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneActionSkipCondInfo), ConfigDataBattleSceneActionSkipCondInfo.Parser, new string[5] { "ID", "BattleSceneActionSkipCondType", "Param1", "Param2", "Param3" }, null, null, null)
		}));
	}
}
