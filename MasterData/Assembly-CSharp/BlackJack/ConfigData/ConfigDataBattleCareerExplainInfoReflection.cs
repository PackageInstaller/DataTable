using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleCareerExplainInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleCareerExplainInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQmF0dGxlQ2FyZWVyRXhwbGFpbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpoBCiFDb25maWdEYXRhQmF0dGxlQ2FyZWVy\r\n            RXhwbGFpbkluZm8SCgoCSUQYAiABKAUSOwoEVHlwZRgDIAEoDjItLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkJhdHRsZUNhcmVlckV4cGxhaW5UeXBlEhMKC1Rp\r\n            dGxlU3RyS2V5GAQgASgJEhcKD0Rlc2NyaWJsZVN0cktleRgFIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleCareerExplainInfo), ConfigDataBattleCareerExplainInfo.Parser, new string[4] { "ID", "Type", "TitleStrKey", "DescribleStrKey" }, null, null, null)
		}));
	}
}
