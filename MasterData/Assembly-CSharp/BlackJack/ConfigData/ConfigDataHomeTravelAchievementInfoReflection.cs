using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelAchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelAchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhSG9tZVRyYXZlbEFjaGlldmVtZW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ieQojQ29uZmlnRGF0YUhvbWVUcmF2ZWxB\r\n            Y2hpZXZlbWVudEluZm8SCgoCSUQYAiABKAUSEwoLRXZlbnRUZXh0SWQYAyAB\r\n            KAUSDgoGUmV3YXJkGAQgASgFEhAKCFRpdGxlTG9jGAUgASgJEg8KB0Rlc2NM\r\n            b2MYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelAchievementInfo), ConfigDataHomeTravelAchievementInfo.Parser, new string[5] { "ID", "EventTextId", "Reward", "TitleLoc", "DescLoc" }, null, null, null)
		}));
	}
}
