using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleActorShieldInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleActorShieldInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQmF0dGxlQWN0b3JTaGllbGRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKCAwofQ29uZmlnRGF0YUJhdHRsZUFjdG9yU2hp\r\n            ZWxkSW5mbxIKCgJJRBgCIAEoBRIOCgZJbml0SHAYAyABKAUSDQoFSHBNYXgY\r\n            BCABKAUSFwoPUmVzdG9yZUludGVydmFsGAUgASgFEhwKFEF0dGFjaEJ1Zklk\r\n            T25SZXN0b3JlGAYgAygFEhsKE0F0dGFjaEJ1ZklkT25Ccm9rZW4YByADKAUS\r\n            IAoYRGlzcGVyc2VCdWZDYXRlZ29yeVNldElkGAggASgFEiEKGVNoaWVsZEhw\r\n            QWRkQnlIcE1heFBlcmNlbnQYCSABKAUSGQoRSHBXaGVuQmF0dGxlQmVnaW4Y\r\n            CiABKAUSNAoKU2hpZWxkVHlwZRgLIAEoDjIgLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLlNoaWVsZFR5cGUSEwoLRml4ZWREYW1hZ2UYDCABKAUSHAoUSW1tdW5l\r\n            QWJzb2x1dGVEYW1hZ2UYDSABKAUSFwoPSW1tdW5lQnVmRGFtYWdlGA4gASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleActorShieldInfo), ConfigDataBattleActorShieldInfo.Parser, new string[13]
			{
				"ID", "InitHp", "HpMax", "RestoreInterval", "AttachBufIdOnRestore", "AttachBufIdOnBroken", "DisperseBufCategorySetId", "ShieldHpAddByHpMaxPercent", "HpWhenBattleBegin", "ShieldType",
				"FixedDamage", "ImmuneAbsoluteDamage", "ImmuneBufDamage"
			}, null, null, null)
		}));
	}
}
