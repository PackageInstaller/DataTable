using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenPracticeNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenPracticeNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhRmVuZ1NoZW5QcmFjdGljZU5vZGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLzAwoiQ29uZmlnRGF0YUZlbmdTaGVuUHJh\r\n            Y3RpY2VOb2RlSW5mbxIKCgJJRBgCIAEoBRIPCgdDaGllZklkGAMgASgFEg8K\r\n            B1JvdW5kSWQYBCABKAUSEAoIUHJlTm9kZXMYBSADKAUSTAoUTmVlZFRyYWlu\r\n            aW5nUHJvcGVydHkYBiADKAsyLi5CbGFja0phY2suQ29uZmlnRGF0YS5GZW5n\r\n            U2hlblRyYWluaW5nUHJvcGVydHkSEgoKQWRkVGVhbUV4cBgHIAEoBRIVCg1V\r\n            bmxvY2tGYUJhb0lkGAggASgFEjgKD1VubG9ja0FmZml4VHlwZRgJIAEoDjIf\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkFmZml4VHlwZRI7CgpFZmZlY3RUeXBl\r\n            GAogASgOMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWZmaXhFZmZlY3RUYXJn\r\n            ZXQSDQoFUGFyYW0YCyABKAUSEwoLU3BlY2lmeUJ1ZmYYDCABKAUSFQoNU3Bl\r\n            Y2lmeUNoYXJJZBgNIAEoBRIdChVOb2RlTm9ybWFsSWNvblJlc1BhdGgYDiAB\r\n            KAkSGwoTTm9kZUdyYXlJY29uUmVzUGF0aBgPIAEoCRISCgpOYW1lU3RyS2V5\r\n            GBAgASgJEhIKCkRlc2NTdHJLZXkYESABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenPracticeNodeInfo), ConfigDataFengShenPracticeNodeInfo.Parser, new string[16]
			{
				"ID", "ChiefId", "RoundId", "PreNodes", "NeedTrainingProperty", "AddTeamExp", "UnlockFaBaoId", "UnlockAffixType", "EffectType", "Param",
				"SpecifyBuff", "SpecifyCharId", "NodeNormalIconResPath", "NodeGrayIconResPath", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
