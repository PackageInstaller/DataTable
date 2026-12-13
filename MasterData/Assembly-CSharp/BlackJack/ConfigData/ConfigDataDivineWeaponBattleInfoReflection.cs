using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRGl2aW5lV2VhcG9uQmF0dGxlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ixAEKIENvbmZpZ0RhdGFEaXZpbmVXZWFwb25C\r\n            YXR0bGVJbmZvEgoKAklEGAIgASgFEhUKDUJhdHRsZVNjZW5lSWQYAyABKAUS\r\n            FwoPUGxheWVyRXhwUmV3YXJkGAQgASgFEhUKDUNoYXJFeHBSZXdhcmQYBSAB\r\n            KAUSFQoNRW5lcmd5U3VjY2VzcxgGIAEoBRIOCgZNaW5NYXAYByABKAkSEgoK\r\n            TmFtZVN0cktleRgIIAEoCRISCgpEZXNjU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponBattleInfo), ConfigDataDivineWeaponBattleInfo.Parser, new string[8] { "ID", "BattleSceneId", "PlayerExpReward", "CharExpReward", "EnergySuccess", "MinMap", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
