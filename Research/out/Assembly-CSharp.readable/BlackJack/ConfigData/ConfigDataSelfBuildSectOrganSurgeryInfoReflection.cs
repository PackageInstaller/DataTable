using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectOrganSurgeryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectOrganSurgeryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhU2VsZkJ1aWxkU2VjdE9yZ2FuU3VyZ2VyeUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIvQDCidDb25maWdEYXRhU2VsZkJ1\r\n            aWxkU2VjdE9yZ2FuU3VyZ2VyeUluZm8SCgoCSUQYAiABKAUSPAoFU3RhdGUY\r\n            AyABKA4yLS5CbGFja0phY2suQ29uZmlnRGF0YS5TQlNlY3RPcmdhblN1cmdl\r\n            cnlTdGF0ZRI9ChBVbmxvY2tDb25kaXRpb25zGAQgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIxCglTdHVkeUNvc3QYBSADKAsy\r\n            Hi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxJGCgpFZmZlY3RUeXBl\r\n            GAYgASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU0JTZWN0T3JnYW5TdXJn\r\n            ZXJ5RWZmZWN0VHlwZRIOCgZQYXJhbXMYByADKAUSEgoKQ2F0ZWdvcnlJRBgI\r\n            IAEoBRIQCghJY29uUGF0aBgJIAEoCRIsCgZSYXJpdHkYCiABKA4yHC5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5SYXJpdHkSGAoQRWZmZWN0RGVzY1N0cktleRgL\r\n            IAEoCRISCgpOYW1lU3RyS2V5GAwgASgJEhgKEFNlY3JldE5hbWVTdHJLZXkY\r\n            DSABKAkSGQoRR2V0UGF0aERlc2NTdHJLZXkYDiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectOrganSurgeryInfo), ConfigDataSelfBuildSectOrganSurgeryInfo.Parser, new string[13]
			{
				"ID", "State", "UnlockConditions", "StudyCost", "EffectType", "Params", "CategoryID", "IconPath", "Rarity", "EffectDescStrKey",
				"NameStrKey", "SecretNameStrKey", "GetPathDescStrKey"
			}, null, null, null)
		}));
	}
}
