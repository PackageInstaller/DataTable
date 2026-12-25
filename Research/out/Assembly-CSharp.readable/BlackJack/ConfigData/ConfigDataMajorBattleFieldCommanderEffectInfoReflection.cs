using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldCommanderEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldCommanderEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZENvbW1hbmRlckVmZmVjdElu\r\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpQCCi1Db25maWdEYXRh\r\n            TWFqb3JCYXR0bGVGaWVsZENvbW1hbmRlckVmZmVjdEluZm8SCgoCSUQYAiAB\r\n            KAUSRwoEVHlwZRgDIAEoDjI5LkJsYWNrSmFjay5Db25maWdEYXRhLk1ham9y\r\n            QmF0dGxlRmllbGRDb21tYW5kZXJFZmZlY3RUeXBlEgoKAlAxGAQgASgFEgoK\r\n            AlAyGAUgASgFEgoKAlAzGAYgASgFEgoKAlA0GAcgASgFEgoKAlA1GAggASgF\r\n            ElIKEFVubG9ja0NvbmRpdGlvbnMYCSADKAsyOC5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5NYWpvckJhdHRsZUZpZWxkRXZlbnRDb25kaXRpb25JdGVtYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldCommanderEffectInfo), ConfigDataMajorBattleFieldCommanderEffectInfo.Parser, new string[8] { "ID", "Type", "P1", "P2", "P3", "P4", "P5", "UnlockConditions" }, null, null, null)
		}));
	}
}
