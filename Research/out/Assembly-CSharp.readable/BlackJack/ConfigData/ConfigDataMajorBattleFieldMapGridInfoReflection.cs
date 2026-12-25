using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldMapGridInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldMapGridInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZE1hcEdyaWRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKzAgolQ29uZmlnRGF0YU1ham9yQmF0\r\n            dGxlRmllbGRNYXBHcmlkSW5mbxIKCgJJRBgCIAEoBRINCgVNYXBJZBgDIAEo\r\n            BRI8CgRLaW5kGAQgASgOMi4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWFqb3JC\r\n            YXR0bGVGaWVsZEdyaWRLaW5kEgkKAVgYBSABKAUSCQoBWRgGIAEoBRJICgxJ\r\n            bml0aWFsT3duZXIYByABKA4yMi5CbGFja0phY2suQ29uZmlnRGF0YS5NYWpv\r\n            ckJhdHRsZUZpZWxkSW5pdGlhbE93bmVyEhYKDkJhdHRsZVNjZW5lSWRzGAgg\r\n            AygFEhEKCUVmZmVjdElkcxgJIAMoBRISCgpOYW1lU3RyS2V5GAogASgJEhIK\r\n            CkRlc2NTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldMapGridInfo), ConfigDataMajorBattleFieldMapGridInfo.Parser, new string[10] { "ID", "MapId", "Kind", "X", "Y", "InitialOwner", "BattleSceneIds", "EffectIds", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
