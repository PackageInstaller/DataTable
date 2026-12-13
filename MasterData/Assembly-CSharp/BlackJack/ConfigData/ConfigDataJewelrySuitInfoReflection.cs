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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhSmV3ZWxyeVN1aXRJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLcAQoZQ29uZmlnRGF0YUpld2VscnlTdWl0SW5mbxIKCgJJ\r\n            RBgCIAEoBRIRCglKZXdlbHJpZXMYAyADKAUSFQoNRWZmZWN0QnVmZklkMRgE\r\n            IAMoBRITCgtKZXdlbHJ5TnVtMRgFIAEoBRIVCg1FZmZlY3RCdWZmSWQyGAYg\r\n            AygFEhMKC0pld2VscnlOdW0yGAcgASgFEhIKCk5hbWVTdHJLZXkYCCABKAkS\r\n            GQoRRWZmZWN0MU5hbWVTdHJLZXkYCSABKAkSGQoRRWZmZWN0Mk5hbWVTdHJL\r\n            ZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJewelrySuitInfo), ConfigDataJewelrySuitInfo.Parser, new string[9] { "ID", "Jewelries", "EffectBuffId1", "JewelryNum1", "EffectBuffId2", "JewelryNum2", "NameStrKey", "Effect1NameStrKey", "Effect2NameStrKey" }, null, null, null)
		}));
	}
}
