using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaPublicHeroPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaPublicHeroPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhUGVha0FyZW5hUHVibGljSGVyb1Bvb2xJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLmAQolQ29uZmlnRGF0YVBlYWtBcmVu\n            YVB1YmxpY0hlcm9Qb29sSW5mbxIKCgJJRBgCIAEoBRIYChBJbmNsdXNpdmVN\n            aW5SYW5rGAMgASgFEhgKEEV4Y2x1c2l2ZU1heFJhbmsYBCABKAUSGQoRSW5j\n            bHVzaXZlTWluUmFuZ2UYBSABKAUSGQoRRXhjbHVzaXZlTWF4UmFuZ2UYBiAB\n            KAUSGQoRSW5jbHVzaXZlTWluUG93ZXIYByABKAUSFAoMTWluU291bExldmVs\n            GAggASgFEhYKDk1pbldlYXBvbkxldmVsGAkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaPublicHeroPoolInfo), ConfigDataPeakArenaPublicHeroPoolInfo.Parser, new string[8] { "ID", "InclusiveMinRank", "ExclusiveMaxRank", "InclusiveMinRange", "ExclusiveMaxRange", "InclusiveMinPower", "MinSoulLevel", "MinWeaponLevel" }, null, null, null)
		}));
	}
}
