using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterExclusiveMaterialInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterExclusiveMaterialInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhQ2hhcmFjdGVyRXhjbHVzaXZlTWF0ZXJpYWxJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKHAgooQ29uZmlnRGF0YUNoYXJh\r\n            Y3RlckV4Y2x1c2l2ZU1hdGVyaWFsSW5mbxIKCgJJRBgCIAEoBRIcChRJbm5l\r\n            clBvd2VyTWF0ZXJpYWxJZBgDIAMoBRIeChZEaXZpbmVXZWFwb25NYXRlcmlh\r\n            bElkGAQgAygFEhwKFElubmVyRm9yY2VNYXRlcmlhbElkGAUgAygFEh0KFUFy\r\n            Y2FuZVNraWxsTWF0ZXJpYWxJZBgGIAMoBRIcChRTdGFyQ3J5c3RhbEF0dGFj\r\n            a1NTUhgHIAMoBRIcChRTdGFyQ3J5c3RhbERlZmVuZFNTUhgIIAMoBRIYChBT\r\n            dGFyQ3J5c3RhbEhwU1NSGAkgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterExclusiveMaterialInfo), ConfigDataCharacterExclusiveMaterialInfo.Parser, new string[8] { "ID", "InnerPowerMaterialId", "DivineWeaponMaterialId", "InnerForceMaterialId", "ArcaneSkillMaterialId", "StarCrystalAttackSSR", "StarCrystalDefendSSR", "StarCrystalHpSSR" }, null, null, null)
		}));
	}
}
