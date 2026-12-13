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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhQ2hhcmFjdGVyRm9vdHByaW50QWNoaWV2ZW1lbnRJbmZv\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKPAQorQ29uZmlnRGF0YUNo\n            YXJhY3RlckZvb3RwcmludEFjaGlldmVtZW50SW5mbxIKCgJJRBgCIAEoBRIS\n            CgpWZXJzaW9uVGFnGAMgASgFEhkKEUFjaGlldmVtZW50R3JvdXBzGAQgAygF\n            Eg8KB1NUQVJQT1MYBSABKAUSFAoMQWNoaWV2ZUxldmVsGAYgASgFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterFootprintAchievementInfo), ConfigDataCharacterFootprintAchievementInfo.Parser, new string[5] { "ID", "VersionTag", "AchievementGroups", "STARPOS", "AchieveLevel" }, null, null, null)
		}));
	}
}
