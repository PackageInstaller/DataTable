using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZE1hcEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlkKIUNvbmZpZ0RhdGFNYWpvckJhdHRsZUZp\r\n            ZWxkTWFwSW5mbxIKCgJJRBgCIAEoBRISCgpIb21lR3JpZElkGAMgASgFEhQK\r\n            DFRhcmdldEdyaWRJZBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldMapInfo), ConfigDataMajorBattleFieldMapInfo.Parser, new string[3] { "ID", "HomeGridId", "TargetGridId" }, null, null, null)
		}));
	}
}
