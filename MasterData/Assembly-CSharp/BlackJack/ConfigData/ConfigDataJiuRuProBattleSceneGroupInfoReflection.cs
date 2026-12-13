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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhSml1UnVQcm9CYXR0bGVTY2VuZUdyb3VwSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iewomQ29uZmlnRGF0YUppdVJ1UHJv\r\n            QmF0dGxlU2NlbmVHcm91cEluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJZBgD\r\n            IAEoBRIQCghNaW5MZXZlbBgEIAEoBRIQCghNYXhMZXZlbBgFIAEoBRIQCghM\r\n            ZXZlbElkcxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProBattleSceneGroupInfo), ConfigDataJiuRuProBattleSceneGroupInfo.Parser, new string[5] { "ID", "GroupId", "MinLevel", "MaxLevel", "LevelIds" }, null, null, null)
		}));
	}
}
