using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleAchievementConditionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleAchievementConditionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQmF0dGxlQWNoaWV2ZW1lbnRDb25kaXRpb24ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIocCCiRDb25maWdEYXRhQmF0dGxlQWNo\r\n            aWV2ZW1lbnRDb25kaXRpb24SCgoCSUQYAiABKAUSSwoNQ29uZGl0aW9uVHlw\r\n            ZRgDIAEoDjI0LkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUFjaGlldmVt\r\n            ZW50Q29uZGl0aW9uVHlwZRIXCg9Db25kaXRpb25QYXJhbTEYBCADKAUSFwoP\r\n            Q29uZGl0aW9uUGFyYW0yGAUgAygFEjsKD0NvbmRpdGlvblBhcmFtMxgGIAMo\r\n            CzIiLkJsYWNrSmFjay5Db25maWdEYXRhLkdyaWRQb3NpdGlvbhIXCg9Db25k\r\n            aXRpb25QYXJhbTQYByADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleAchievementCondition), ConfigDataBattleAchievementCondition.Parser, new string[6] { "ID", "ConditionType", "ConditionParam1", "ConditionParam2", "ConditionParam3", "ConditionParam4" }, null, null, null)
		}));
	}
}
