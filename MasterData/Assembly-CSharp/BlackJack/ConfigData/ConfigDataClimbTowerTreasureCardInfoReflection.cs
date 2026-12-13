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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItgDCiRDb25maWdEYXRhQ2xpbWJUb3dl\r\n            clRyZWFzdXJlQ2FyZEluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZpdHlJZBgD\r\n            IAEoBRJKChBUcmVhc3VyZUNhcmRUeXBlGAQgASgOMjAuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuQ2xpbWJUb3dlclRyZWFzdXJlQ2FyZFR5cGUSDgoGQ2hhcklk\r\n            GAUgAygFEgoKAlAxGAYgASgFEgoKAlAyGAcgASgFEkAKDlByb3BlcnRpZXNM\r\n            aXN0GAggAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29tbW9uUHJvcGVy\r\n            dHlJbmZvEhMKC1VubG9ja0NvbmRzGAkgAygFEhcKD1N0YWNrTGltaXRDb3Vu\r\n            dBgKIAEoBRIOCgZSYXJpdHkYCyABKAUSDAoESWNvbhgMIAEoCRISCgpOYW1l\r\n            U3RyS2V5GA0gASgJEhoKEkl0ZW1EZXNjcmlwdFN0cktleRgOIAEoCRIbChNT\r\n            dG9yeURlc2NyaXB0U3RyS2V5GA8gASgJEh8KF0l0ZW1EZXNjcmlwdFRpdGxl\r\n            U3RyS2V5GBAgASgJEiAKGEl0ZW1EZXNjcmlwdERldGFpbFN0cktleRgRIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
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
