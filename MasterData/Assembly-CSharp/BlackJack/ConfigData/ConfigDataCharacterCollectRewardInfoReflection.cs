using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterCollectRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterCollectRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQ2hhcmFjdGVyQ29sbGVjdFJld2FyZEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIkYKJENvbmZpZ0RhdGFDaGFyYWN0ZXJD\n            b2xsZWN0UmV3YXJkSW5mbxIKCgJJRBgCIAEoBRISCgpEcm9wUmV3YXJkGAMg\n            ASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterCollectRewardInfo), ConfigDataCharacterCollectRewardInfo.Parser, new string[2] { "ID", "DropReward" }, null, null, null)
		}));
	}
}
