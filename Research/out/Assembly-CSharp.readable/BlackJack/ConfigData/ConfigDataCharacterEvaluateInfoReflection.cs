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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2hhcmFjdGVyRXZhbHVhdGVJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byK6AgofQ29uZmlnRGF0YUNoYXJhY3RlckV2YWx1\r\n            YXRlSW5mbxIKCgJJRBgCIAEoBRIUCgxDaGFyTWluTGV2ZWwYAyABKAUSFAoM\r\n            Q2hhck1heExldmVsGAQgASgFEhUKDVdlYXBvblF1YWxpdHkYBSADKAUSFgoO\r\n            V2VhcG9uUXVhbGl0eVIYBiADKAUSGQoRV2VhcG9uRW5oYW5jZUxpc3QYByAD\r\n            KAUSEgoKRXF1aXBMZXZlbBgIIAMoBRIRCglTb3VsTGV2ZWwYCSADKAUSFAoM\r\n            RGVzdGlueUxldmVsGAogAygFEgwKBFN0YXIYCyADKAUSEAoIU1NSUG93ZXIY\r\n            DCADKAUSDwoHU1JQb3dlchgNIAMoBRIOCgZSUG93ZXIYDiADKAUSFwoPSW5u\r\n            ZXJNYWluQnJhbmNoGA8gAygFYgZwcm90bzM="), new FileDescriptor[2]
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
