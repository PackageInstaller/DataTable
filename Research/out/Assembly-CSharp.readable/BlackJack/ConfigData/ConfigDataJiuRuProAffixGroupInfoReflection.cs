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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhSml1UnVQcm9BZmZpeEdyb3VwSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iVAogQ29uZmlnRGF0YUppdVJ1UHJvQWZmaXhH\r\n            cm91cEluZm8SCgoCSUQYAiABKAUSEAoIQWZmaXhJZHMYAyADKAUSEgoKTGV2\r\n            ZWxSYW5nZRgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProAffixGroupInfo), ConfigDataJiuRuProAffixGroupInfo.Parser, new string[3] { "ID", "AffixIds", "LevelRange" }, null, null, null)
		}));
	}
}
