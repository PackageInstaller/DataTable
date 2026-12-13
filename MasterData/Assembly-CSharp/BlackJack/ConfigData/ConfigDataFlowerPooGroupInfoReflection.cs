using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFlowerPooGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFlowerPooGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhRmxvd2VyUG9vR3JvdXBJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byLTAQocQ29uZmlnRGF0YUZsb3dlclBvb0dyb3VwSW5m\n            bxIKCgJJRBgCIAEoBRIPCgdOb2RlSWRzGAMgAygFEjIKClVubG9ja0NvbmQY\n            BCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kSW5mbxIVCg1Ob2Rl\n            R3JvdXBOYW1lGAUgASgJEhUKDUxpbmVHcm91cE5hbWUYBiABKAkSFwoPR3Jv\n            dXBOYW1lU3RyS2V5GAcgASgJEhsKE1VubG9ja0NvbmRUaXBTdHJLZXkYCCAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFlowerPooGroupInfo), ConfigDataFlowerPooGroupInfo.Parser, new string[7] { "ID", "NodeIds", "UnlockCond", "NodeGroupName", "LineGroupName", "GroupNameStrKey", "UnlockCondTipStrKey" }, null, null, null)
		}));
	}
}
