using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterFootprintAchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterFootprintAchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhQ2hhcmFjdGVyRm9vdHByaW50QWNoaWV2ZW1lbnRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKPAQorQ29uZmlnRGF0YUNo\r\n            YXJhY3RlckZvb3RwcmludEFjaGlldmVtZW50SW5mbxIKCgJJRBgCIAEoBRIS\r\n            CgpWZXJzaW9uVGFnGAMgASgFEhkKEUFjaGlldmVtZW50R3JvdXBzGAQgAygF\r\n            Eg8KB1NUQVJQT1MYBSABKAUSFAoMQWNoaWV2ZUxldmVsGAYgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterFootprintAchievementInfo), ConfigDataCharacterFootprintAchievementInfo.Parser, new string[5] { "ID", "VersionTag", "AchievementGroups", "STARPOS", "AchieveLevel" }, null, null, null)
		}));
	}
}
