using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJewelrySuitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJewelrySuitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhSmV3ZWxyeVN1aXRJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLcAQoZQ29uZmlnRGF0YUpld2VscnlTdWl0SW5mbxIKCgJJ\n            RBgCIAEoBRIRCglKZXdlbHJpZXMYAyADKAUSFQoNRWZmZWN0QnVmZklkMRgE\n            IAMoBRITCgtKZXdlbHJ5TnVtMRgFIAEoBRIVCg1FZmZlY3RCdWZmSWQyGAYg\n            AygFEhMKC0pld2VscnlOdW0yGAcgASgFEhIKCk5hbWVTdHJLZXkYCCABKAkS\n            GQoRRWZmZWN0MU5hbWVTdHJLZXkYCSABKAkSGQoRRWZmZWN0Mk5hbWVTdHJL\n            ZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJewelrySuitInfo), ConfigDataJewelrySuitInfo.Parser, new string[9] { "ID", "Jewelries", "EffectBuffId1", "JewelryNum1", "EffectBuffId2", "JewelryNum2", "NameStrKey", "Effect1NameStrKey", "Effect2NameStrKey" }, null, null, null)
		}));
	}
}
