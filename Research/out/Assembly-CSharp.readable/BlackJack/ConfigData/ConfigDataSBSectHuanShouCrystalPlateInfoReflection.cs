using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalPlateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalPlateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsUGxhdGVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKqAgooQ29uZmlnRGF0YVNCU2Vj\r\n            dEh1YW5TaG91Q3J5c3RhbFBsYXRlSW5mbxIKCgJJRBgCIAEoBRIQCghTZWFz\r\n            b25JZBgDIAEoBRIXCg9VbmxvY2tTZWN0TGV2ZWwYBCABKAUSRgoXRmVhdHVy\r\n            ZUFjdGl2ZUNvbmRpdGlvbnMYBSADKAsyJS5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5BY3RpdmVDb25kaXRpb24SEwoLRmVhdHVyZUJ1ZmYYBiABKAUSDAoESWNv\r\n            bhgHIAEoCRIRCglCaWdQcmVmYWIYCCABKAkSDwoHTmFtZUtleRgJIAEoCRId\r\n            ChVBY3RpdmVDb25kaXRpb25TdHJLZXkYCiABKAkSGQoRRmVhdHVyZVRlcm1T\r\n            dHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalPlateInfo), ConfigDataSBSectHuanShouCrystalPlateInfo.Parser, new string[10] { "ID", "SeasonId", "UnlockSectLevel", "FeatureActiveConditions", "FeatureBuff", "Icon", "BigPrefab", "NameKey", "ActiveConditionStrKey", "FeatureTermStrKey" }, null, null, null)
		}));
	}
}
