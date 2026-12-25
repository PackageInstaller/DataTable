using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleRecordSaveRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleRecordSaveRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQmF0dGxlUmVjb3JkU2F2ZVJ1bGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJ8CiJDb25maWdEYXRhQmF0dGxlUmVjb3Jk\r\n            U2F2ZVJ1bGVJbmZvEgoKAklEGAIgASgFEjQKCkJhdHRsZVR5cGUYAyABKA4y\r\n            IC5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVUeXBlEhQKDE1heFNhdmVD\r\n            b3VudBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleRecordSaveRuleInfo), ConfigDataBattleRecordSaveRuleInfo.Parser, new string[3] { "ID", "BattleType", "MaxSaveCount" }, null, null, null)
		}));
	}
}
