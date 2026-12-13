using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProBattleSceneGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProBattleSceneGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhSml1UnVQcm9CYXR0bGVTY2VuZUdyb3VwSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iewomQ29uZmlnRGF0YUppdVJ1UHJv\n            QmF0dGxlU2NlbmVHcm91cEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJZBgD\n            IAEoBRIQCghNaW5MZXZlbBgEIAEoBRIQCghNYXhMZXZlbBgFIAEoBRIQCghM\n            ZXZlbElkcxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProBattleSceneGroupInfo), ConfigDataJiuRuProBattleSceneGroupInfo.Parser, new string[5] { "ID", "GroupId", "MinLevel", "MaxLevel", "LevelIds" }, null, null, null)
		}));
	}
}
