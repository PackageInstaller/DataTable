using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProAffixGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProAffixGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhSml1UnVQcm9BZmZpeEdyb3VwSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iVAogQ29uZmlnRGF0YUppdVJ1UHJvQWZmaXhH\n            cm91cEluZm8SCgoCSUQYAiABKAUSEAoIQWZmaXhJZHMYAyADKAUSEgoKTGV2\n            ZWxSYW5nZRgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProAffixGroupInfo), ConfigDataJiuRuProAffixGroupInfo.Parser, new string[3] { "ID", "AffixIds", "LevelRange" }, null, null, null)
		}));
	}
}
