using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWishJewelryGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWishJewelryGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhV2lzaEpld2VscnlHcm91cEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIksKHkNvbmZpZ0RhdGFXaXNoSmV3ZWxyeUdyb3Vw\n            SW5mbxIKCgJJRBgCIAEoBRINCgVJdGVtcxgDIAMoBRIOCgZJc1JhcmUYBCAB\n            KAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWishJewelryGroupInfo), ConfigDataWishJewelryGroupInfo.Parser, new string[3] { "ID", "Items", "IsRare" }, null, null, null)
		}));
	}
}
