using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterEquipRarityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterEquipRarityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhcmFjdGVyRXF1aXBSYXJpdHlJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLlAQoiQ29uZmlnRGF0YUNoYXJhY3RlckVx\r\n            dWlwUmFyaXR5SW5mbxIKCgJJRBgCIAEoBRI7CglFcXVpcFR5cGUYAyABKA4y\r\n            KC5CbGFja0phY2suQ29uZmlnRGF0YS5DaGFyYWN0ZXJFcXVpcFR5cGUSLAoG\r\n            UmFyaXR5GAQgASgOMhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EhIK\r\n            Ck1heFNlY3Rpb24YBSABKAUSDAoESWNvbhgGIAEoCRISCgpOYW1lU3RyS2V5\r\n            GAcgASgJEhIKCkRlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterEquipRarityInfo), ConfigDataCharacterEquipRarityInfo.Parser, new string[7] { "ID", "EquipType", "Rarity", "MaxSection", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
