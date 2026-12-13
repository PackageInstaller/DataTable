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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhQ2hhcmFjdGVyRXhjbHVzaXZlTWF0ZXJpYWxJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKHAgooQ29uZmlnRGF0YUNoYXJh\n            Y3RlckV4Y2x1c2l2ZU1hdGVyaWFsSW5mbxIKCgJJRBgCIAEoBRIcChRJbm5l\n            clBvd2VyTWF0ZXJpYWxJZBgDIAMoBRIeChZEaXZpbmVXZWFwb25NYXRlcmlh\n            bElkGAQgAygFEhwKFElubmVyRm9yY2VNYXRlcmlhbElkGAUgAygFEh0KFUFy\n            Y2FuZVNraWxsTWF0ZXJpYWxJZBgGIAMoBRIcChRTdGFyQ3J5c3RhbEF0dGFj\n            a1NTUhgHIAMoBRIcChRTdGFyQ3J5c3RhbERlZmVuZFNTUhgIIAMoBRIYChBT\n            dGFyQ3J5c3RhbEhwU1NSGAkgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterExclusiveMaterialInfo), ConfigDataCharacterExclusiveMaterialInfo.Parser, new string[8] { "ID", "InnerPowerMaterialId", "DivineWeaponMaterialId", "InnerForceMaterialId", "ArcaneSkillMaterialId", "StarCrystalAttackSSR", "StarCrystalDefendSSR", "StarCrystalHpSSR" }, null, null, null)
		}));
	}
}
