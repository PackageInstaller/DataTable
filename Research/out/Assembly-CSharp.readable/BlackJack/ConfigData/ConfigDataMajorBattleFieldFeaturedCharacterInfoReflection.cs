using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldFeaturedCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldFeaturedCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjVDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEZlYXR1cmVkQ2hhcmFjdGVy\r\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\r\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iigEKL0NvbmZpZ0Rh\r\n            dGFNYWpvckJhdHRsZUZpZWxkRmVhdHVyZWRDaGFyYWN0ZXJJbmZvEgoKAklE\r\n            GAIgASgFEg8KB0dyb3VwSWQYAyABKAUSEwoLQ2hhcmFjdGVySWQYBCABKAUS\r\n            EQoJRWZmZWN0SWRzGAUgAygFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldFeaturedCharacterInfo), ConfigDataMajorBattleFieldFeaturedCharacterInfo.Parser, new string[5] { "ID", "GroupId", "CharacterId", "EffectIds", "DescStrKey" }, null, null, null)
		}));
	}
}
