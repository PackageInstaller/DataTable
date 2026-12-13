using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTreasureCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTreasureCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItgDCiRDb25maWdEYXRhQ2xpbWJUb3dl\n            clRyZWFzdXJlQ2FyZEluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJZBgD\n            IAEoBRJKChBUcmVhc3VyZUNhcmRUeXBlGAQgASgOMjAuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZFR5cGUSDgoGQ2hhcklk\n            GAUgAygFEgoKAlAxGAYgASgFEgoKAlAyGAcgASgFEkAKDlByb3BlcnRpZXNM\n            aXN0GAggAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29tbW9uUHJvcGVy\n            dHlJbmZvEhMKC1VubG9ja0NvbmRzGAkgAygFEhcKD1N0YWNrTGltaXRDb3Vu\n            dBgKIAEoBRIOCgZSYXJpdHkYCyABKAUSDAoESWNvbhgMIAEoCRISCgpOYW1l\n            U3RyS2V5GA0gASgJEhoKEkl0ZW1EZXNjcmlwdFN0cktleRgOIAEoCRIbChNT\n            dG9yeURlc2NyaXB0U3RyS2V5GA8gASgJEh8KF0l0ZW1EZXNjcmlwdFRpdGxl\n            U3RyS2V5GBAgASgJEiAKGEl0ZW1EZXNjcmlwdERldGFpbFN0cktleRgRIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTreasureCardInfo), ConfigDataClimbTowerTreasureCardInfo.Parser, new string[16]
			{
				"ID", "ActivityId", "TreasureCardType", "CharId", "P1", "P2", "PropertiesList", "UnlockConds", "StackLimitCount", "Rarity",
				"Icon", "NameStrKey", "ItemDescriptStrKey", "StoryDescriptStrKey", "ItemDescriptTitleStrKey", "ItemDescriptDetailStrKey"
			}, null, null, null)
		}));
	}
}
