using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectOrganLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectOrganLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU2VsZkJ1aWxkU2VjdE9yZ2FuTGV2ZWxJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLIAgolQ29uZmlnRGF0YVNlbGZCdWls\n            ZFNlY3RPcmdhbkxldmVsSW5mbxIKCgJJRBgCIAEoBRIPCgdPcmdhbklkGAMg\n            ASgFEhIKCk9yZ2FuTGV2ZWwYBCABKAUSEwoLQ2hhcmFjdGVySWQYBSABKAUS\n            EwoLRmFjaWxpdGllSWQYBiABKAUSQgoVVXBncmFkYXRpb25Db25kaXRpb25z\n            GAcgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxI3\n            Cg9VcGdyYWRhdGlvbkNvc3QYCCADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0\n            YS5JdGVtSW5mbxIWCg5LaWxsUmVwdXRhdGlvbhgJIAEoBRINCgVQb3dlchgK\n            IAEoBRIMCgRJY29uGAsgASgJEhIKCk5hbWVTdHJLZXkYDCABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectOrganLevelInfo), ConfigDataSelfBuildSectOrganLevelInfo.Parser, new string[11]
			{
				"ID", "OrganId", "OrganLevel", "CharacterId", "FacilitieId", "UpgradationConditions", "UpgradationCost", "KillReputation", "Power", "Icon",
				"NameStrKey"
			}, null, null, null)
		}));
	}
}
