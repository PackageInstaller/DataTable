using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWishJewelryPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWishJewelryPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhV2lzaEpld2VscnlQb29sSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ikgIKHUNvbmZpZ0RhdGFXaXNoSmV3ZWxyeVBvb2xJ\n            bmZvEgoKAklEGAIgASgFEj4KEFVubG9ja0NvbmRpdGlvbnMYAyADKAsyJC5C\n            bGFja0phY2suQ29uZmlnRGF0YS5Qb29sVW5sb2NrSW5mbxISCgpGaWxsR3Jv\n            dXBzGAQgAygFEhMKC0NvcmVHcm91cElEGAUgASgFEhYKDkd1YXJhbnRlZVRp\n            bWVzGAYgASgFEhQKDFRyYWNrVXBUaW1lcxgHIAEoBRI6ChJTaW5nbGVDb25z\n            dW1lSXRlbXMYCCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5m\n            bxISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWishJewelryPoolInfo), ConfigDataWishJewelryPoolInfo.Parser, new string[8] { "ID", "UnlockConditions", "FillGroups", "CoreGroupID", "GuaranteeTimes", "TrackUpTimes", "SingleConsumeItems", "NameStrKey" }, null, null, null)
		}));
	}
}
