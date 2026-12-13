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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhV2lzaEpld2VscnlQb29sSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ikgIKHUNvbmZpZ0RhdGFXaXNoSmV3ZWxyeVBvb2xJ\r\n            bmZvEgoKAklEGAIgASgFEj4KEFVubG9ja0NvbmRpdGlvbnMYAyADKAsyJC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5Qb29sVW5sb2NrSW5mbxISCgpGaWxsR3Jv\r\n            dXBzGAQgAygFEhMKC0NvcmVHcm91cElEGAUgASgFEhYKDkd1YXJhbnRlZVRp\r\n            bWVzGAYgASgFEhQKDFRyYWNrVXBUaW1lcxgHIAEoBRI6ChJTaW5nbGVDb25z\r\n            dW1lSXRlbXMYCCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5m\r\n            bxISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWishJewelryPoolInfo), ConfigDataWishJewelryPoolInfo.Parser, new string[8] { "ID", "UnlockConditions", "FillGroups", "CoreGroupID", "GuaranteeTimes", "TrackUpTimes", "SingleConsumeItems", "NameStrKey" }, null, null, null)
		}));
	}
}
