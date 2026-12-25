using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeRankInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeRankInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlUmFua0luZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIr4BCiFDb25maWdEYXRhQWJ5c3NsQ2hhbGxl\r\n            bmdlUmFua0luZm8SCgoCSUQYAiABKAUSOgoLTmV3UmFua1R5cGUYAyABKA4y\r\n            JS5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5raW5nTGlzdFR5cGUSOgoLT2xk\r\n            UmFua1R5cGUYBCABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5raW5n\r\n            TGlzdFR5cGUSFQoNUmFua1Jlc2V0VGltZRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeRankInfo), ConfigDataAbysslChallengeRankInfo.Parser, new string[4] { "ID", "NewRankType", "OldRankType", "RankResetTime" }, null, null, null)
		}));
	}
}
