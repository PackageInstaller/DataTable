using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShenlinjindanTemplateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShenlinjindanTemplateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU2hlbmxpbmppbmRhblRlbXBsYXRlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i7gEKI0NvbmZpZ0RhdGFTaGVubGluamlu\n            ZGFuVGVtcGxhdGVJbmZvEgoKAklEGAIgASgFEhcKD05lZWRQbGF5ZXJMZXZl\n            bBgDIAEoBRIRCglDaGFyTGV2ZWwYBCABKAUSGwoTSW5uZXJQb3dlck1haW5M\n            ZXZlbBgFIAEoBRIaChJXZWFwb25FbmhhbmNlTGV2ZWwYBiABKAUSGQoRRXF1\n            aXBFbmhhbmNlTGV2ZWwYByABKAUSGwoTU3RhcmdhemluZ1N0YXJMZXZlbBgI\n            IAMoBRIeChZTdGFyZ2F6aW5nQmlnU3RhckxldmVsGAkgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShenlinjindanTemplateInfo), ConfigDataShenlinjindanTemplateInfo.Parser, new string[8] { "ID", "NeedPlayerLevel", "CharLevel", "InnerPowerMainLevel", "WeaponEnhanceLevel", "EquipEnhanceLevel", "StargazingStarLevel", "StargazingBigStarLevel" }, null, null, null)
		}));
	}
}
