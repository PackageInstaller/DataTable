using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFootprintAchievementGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFootprintAchievementGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhRm9vdHByaW50QWNoaWV2ZW1lbnRHcm91cEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInEKJ0NvbmZpZ0RhdGFGb290cHJp\n            bnRBY2hpZXZlbWVudEdyb3VwSW5mbxIKCgJJRBgCIAEoBRIMCgROYW1lGAMg\n            ASgJEhQKDEFjaGlldmVtZW50cxgEIAMoBRIWCg5DaGFyYWN0ZXJMZXZlbBgF\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFootprintAchievementGroupInfo), ConfigDataFootprintAchievementGroupInfo.Parser, new string[4] { "ID", "Name", "Achievements", "CharacterLevel" }, null, null, null)
		}));
	}
}
