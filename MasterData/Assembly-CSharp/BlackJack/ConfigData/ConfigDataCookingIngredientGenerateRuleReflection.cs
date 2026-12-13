using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCookingIngredientGenerateRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCookingIngredientGenerateRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQ29va2luZ0luZ3JlZGllbnRHZW5lcmF0ZVJ1bGUucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIqkBCidDb25maWdEYXRhQ29va2lu\n            Z0luZ3JlZGllbnRHZW5lcmF0ZVJ1bGUSCgoCSUQYAiABKAUSJAocU3RhZ2VP\n            bmVUb3RhbEluZ3JlZGllbnRDb3VudBgDIAEoBRIkChxTdGFnZVR3b1RvdGFs\n            SW5ncmVkaWVudENvdW50GAQgASgFEiYKHlN0YWdlVGhyZWVUb3RhbEluZ3Jl\n            ZGllbnRDb3VudBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCookingIngredientGenerateRule), ConfigDataCookingIngredientGenerateRule.Parser, new string[4] { "ID", "StageOneTotalIngredientCount", "StageTwoTotalIngredientCount", "StageThreeTotalIngredientCount" }, null, null, null)
		}));
	}
}
