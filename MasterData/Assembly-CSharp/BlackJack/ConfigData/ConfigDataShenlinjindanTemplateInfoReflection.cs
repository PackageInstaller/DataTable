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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU2hlbmxpbmppbmRhblRlbXBsYXRlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i7gEKI0NvbmZpZ0RhdGFTaGVubGluamlu\r\n            ZGFuVGVtcGxhdGVJbmZvEgoKAklEGAIgASgFEhcKD05lZWRQbGF5ZXJMZXZl\r\n            bBgDIAEoBRIRCglDaGFyTGV2ZWwYBCABKAUSGwoTSW5uZXJQb3dlck1haW5M\r\n            ZXZlbBgFIAEoBRIaChJXZWFwb25FbmhhbmNlTGV2ZWwYBiABKAUSGQoRRXF1\r\n            aXBFbmhhbmNlTGV2ZWwYByABKAUSGwoTU3RhcmdhemluZ1N0YXJMZXZlbBgI\r\n            IAMoBRIeChZTdGFyZ2F6aW5nQmlnU3RhckxldmVsGAkgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShenlinjindanTemplateInfo), ConfigDataShenlinjindanTemplateInfo.Parser, new string[8] { "ID", "NeedPlayerLevel", "CharLevel", "InnerPowerMainLevel", "WeaponEnhanceLevel", "EquipEnhanceLevel", "StargazingStarLevel", "StargazingBigStarLevel" }, null, null, null)
		}));
	}
}
