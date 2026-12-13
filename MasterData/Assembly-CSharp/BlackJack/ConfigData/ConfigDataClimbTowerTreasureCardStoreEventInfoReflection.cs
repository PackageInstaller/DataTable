using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreasureCardStoreEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreasureCardStoreEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjRDb25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZFN0b3JlRXZlbnRJ\r\n            bmZvLnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURl\r\n            ZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKCAQouQ29uZmlnRGF0\r\n            YUNsaW1iVG93ZXJUcmVhc3VyZUNhcmRTdG9yZUV2ZW50SW5mbxIKCgJJRBgC\r\n            IAEoBRINCgVDb3VudBgDIAEoBRISCgpTdG9yZUl0ZW1zGAQgAygFEg0KBVJh\r\n            dGlvGAUgAygFEhIKCk5hbWVTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreasureCardStoreEventInfo), ConfigDataClimbTowerTreasureCardStoreEventInfo.Parser, new string[5] { "ID", "Count", "StoreItems", "Ratio", "NameStrKey" }, null, null, null)
		}));
	}
}
