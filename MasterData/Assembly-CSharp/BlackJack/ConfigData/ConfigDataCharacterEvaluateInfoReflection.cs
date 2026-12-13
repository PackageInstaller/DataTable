using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterEvaluateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterEvaluateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQ2hhcmFjdGVyRXZhbHVhdGVJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byK6AgofQ29uZmlnRGF0YUNoYXJhY3RlckV2YWx1\n            YXRlSW5mbxIKCgJJRBgCIAEoBRIUCgxDaGFyTWluTGV2ZWwYAyABKAUSFAoM\n            Q2hhck1heExldmVsGAQgASgFEhUKDVdlYXBvblF1YWxpdHkYBSADKAUSFgoO\n            V2VhcG9uUXVhbGl0eVIYBiADKAUSGQoRV2VhcG9uRW5oYW5jZUxpc3QYByAD\n            KAUSEgoKRXF1aXBMZXZlbBgIIAMoBRIRCglTb3VsTGV2ZWwYCSADKAUSFAoM\n            RGVzdGlueUxldmVsGAogAygFEgwKBFN0YXIYCyADKAUSEAoIU1NSUG93ZXIY\n            DCADKAUSDwoHU1JQb3dlchgNIAMoBRIOCgZSUG93ZXIYDiADKAUSFwoPSW5u\n            ZXJNYWluQnJhbmNoGA8gAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterEvaluateInfo), ConfigDataCharacterEvaluateInfo.Parser, new string[14]
			{
				"ID", "CharMinLevel", "CharMaxLevel", "WeaponQuality", "WeaponQualityR", "WeaponEnhanceList", "EquipLevel", "SoulLevel", "DestinyLevel", "Star",
				"SSRPower", "SRPower", "RPower", "InnerMainBranch"
			}, null, null, null)
		}));
	}
}
