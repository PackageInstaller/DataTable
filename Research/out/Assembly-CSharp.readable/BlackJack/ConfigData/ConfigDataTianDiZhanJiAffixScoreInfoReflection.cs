using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiAffixScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiAffixScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGlhbkRpWmhhbkppQWZmaXhTY29yZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIkYKJENvbmZpZ0RhdGFUaWFuRGlaaGFu\r\n            SmlBZmZpeFNjb3JlSW5mbxIKCgJJRBgCIAEoBRISCgpTY29yZU11bHRpGAMg\r\n            ASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiAffixScoreInfo), ConfigDataTianDiZhanJiAffixScoreInfo.Parser, new string[2] { "ID", "ScoreMulti" }, null, null, null)
		}));
	}
}
