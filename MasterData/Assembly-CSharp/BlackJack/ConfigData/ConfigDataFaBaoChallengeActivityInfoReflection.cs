using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoChallengeActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoChallengeActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhRmFCYW9DaGFsbGVuZ2VBY3Rpdml0eUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIo8BCiRDb25maWdEYXRhRmFCYW9DaGFs\r\n            bGVuZ2VBY3Rpdml0eUluZm8SCgoCSUQYAiABKAUSEAoITGV2ZWxJZHMYAyAD\r\n            KAUSDgoGUnVsZUlkGAQgASgFEhIKCk1pc3Npb25JZHMYBSADKAUSDwoHTW9u\r\n            c3RlchgGIAEoBRIUCgxNb25zdGVyU2tpbGwYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoChallengeActivityInfo), ConfigDataFaBaoChallengeActivityInfo.Parser, new string[6] { "ID", "LevelIds", "RuleId", "MissionIds", "Monster", "MonsterSkill" }, null, null, null)
		}));
	}
}
