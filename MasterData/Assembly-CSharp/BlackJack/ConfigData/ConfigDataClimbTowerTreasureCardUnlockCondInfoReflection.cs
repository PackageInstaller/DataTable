using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreasureCardUnlockCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreasureCardUnlockCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjRDb25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZFVubG9ja0NvbmRJ\n            bmZvLnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURl\n            ZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byLWAQouQ29uZmlnRGF0\n            YUNsaW1iVG93ZXJUcmVhc3VyZUNhcmRVbmxvY2tDb25kSW5mbxIKCgJJRBgC\n            IAEoBRJSCg5VbmxvY2tDb25kVHlwZRgDIAEoDjI6LkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkNsaW1iVG93ZXJUcmVhc3VyZUNhcmRVbmxvY2tDb25kVHlwZRIK\n            CgJQMRgEIAEoBRIKCgJQMhgFIAEoBRIOCgZQTGlzdDEYBiADKAUSHAoUVW5s\n            b2NrRGVzY3JpcHRTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreasureCardUnlockCondInfo), ConfigDataClimbTowerTreasureCardUnlockCondInfo.Parser, new string[6] { "ID", "UnlockCondType", "P1", "P2", "PList1", "UnlockDescriptStrKey" }, null, null, null)
		}));
	}
}
