using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterAchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterAchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQ2hhcmFjdGVyQWNoaWV2ZW1lbnRJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLHAwoiQ29uZmlnRGF0YUNoYXJhY3RlckFj\n            aGlldmVtZW50SW5mbxIKCgJJRBgCIAEoBRI8CgRUeXBlGAMgASgOMi4uQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ2hhcmFjdGVyQWNoaWV2ZW1lbnRUeXBlEkwK\n            DENvbXBsZXRlVHlwZRgEIAEoDjI2LkJsYWNrSmFjay5Db25maWdEYXRhLkNo\n            YXJhY3RlckFjaGlldmVtZW50Q29tcGxldGVUeXBlEgoKAlAxGAUgASgFEgoK\n            AlAyGAYgASgFEgoKAlAzGAcgASgFEgoKAlA0GAggASgFEhEKCUZvb3Rwcmlu\n            dBgJIAEoBRISCgpEcm9wUmV3YXJkGAogASgFEjwKDEdvVG9GdW5jdGlvbhgL\n            IAEoDjImLkJsYWNrSmFjay5Db25maWdEYXRhLkdhbWVGdW5jdGlvblR5cGUS\n            FgoOR29Ub0Z1bmN0aW9uUDEYDCABKAUSFgoOR29Ub0Z1bmN0aW9uUDIYDSAB\n            KAUSFQoNU2tpcFRpY2tldE51bRgOIAEoBRISCgpOYW1lU3RyS2V5GA8gASgJ\n            EhkKEUFjaGlldmVEZXNjU3RyS2V5GBAgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterAchievementInfo), ConfigDataCharacterAchievementInfo.Parser, new string[15]
			{
				"ID", "Type", "CompleteType", "P1", "P2", "P3", "P4", "Footprint", "DropReward", "GoToFunction",
				"GoToFunctionP1", "GoToFunctionP2", "SkipTicketNum", "NameStrKey", "AchieveDescStrKey"
			}, null, null, null)
		}));
	}
}
