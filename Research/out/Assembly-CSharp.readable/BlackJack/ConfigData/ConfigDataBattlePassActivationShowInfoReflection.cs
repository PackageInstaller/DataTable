using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattlePassActivationShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattlePassActivationShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQmF0dGxlUGFzc0FjdGl2YXRpb25TaG93SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i6gEKJkNvbmZpZ0RhdGFCYXR0bGVQ\r\n            YXNzQWN0aXZhdGlvblNob3dJbmZvEgoKAklEGAIgASgFEgwKBEljb24YAyAB\r\n            KAkSEAoISXRlbVNob3cYBCADKAUSPwoXQWR2YW5jZUFjdGl2aXRpb25SZXdh\r\n            cmQYBSADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIUCgxP\r\n            cmdpbmFsUHJpY2UYBiABKAUSEQoJTGV2ZWxVcFRvGAcgASgFEhIKCk5hbWVT\r\n            dHJLZXkYCCABKAkSFgoOVGV4dFNob3dTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattlePassActivationShowInfo), ConfigDataBattlePassActivationShowInfo.Parser, new string[8] { "ID", "Icon", "ItemShow", "AdvanceActivitionReward", "OrginalPrice", "LevelUpTo", "NameStrKey", "TextShowStrKey" }, null, null, null)
		}));
	}
}
