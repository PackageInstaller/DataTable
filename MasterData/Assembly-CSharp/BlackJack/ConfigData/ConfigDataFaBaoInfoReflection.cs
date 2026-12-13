using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhRmFCYW9JbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byKHBQoTQ29uZmlnRGF0YUZhQmFvSW5mbxIKCgJJRBgCIAEoBRItCgRU\r\n            eXBlGAMgASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmFCYW9UeXBlEg8K\r\n            B1NlbEljb24YBCABKAkSDAoESWNvbhgFIAEoCRISCgpCYXR0bGVJY29uGAYg\r\n            ASgJEhEKCVNtYWxsSWNvbhgHIAEoCRINCgVTcGluZRgIIAEoCRIyCglBY3Rv\r\n            clNpZ24YCSABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24S\r\n            NQoLQ2FyZWVyVHlwZXMYCiADKA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5D\r\n            YXJlZXJUeXBlEhUKDURlZmF1bHRCdE5hbWUYCyABKAkSEQoJU291bFNsb3Rz\r\n            GAwgAygFEhQKDEVuY2hhbnRTbG90cxgNIAMoBRI/ChJVbmxvY2tDb25kSW5m\r\n            b0xpc3QYDiADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5GYUJhb0NvbmRJ\r\n            bmZvEjcKD1VubG9ja05lZWRJdGVtcxgPIAMoCzIeLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkl0ZW1JbmZvEhMKC0NoYXJhY3RlcklEGBAgASgFEhIKCkdyb3Vw\r\n            RHVtbXkYESABKAkSEQoJTGluZUR1bW15GBIgASgJEhMKC1NwbmVBbmlOYW1l\r\n            GBMgASgJEgwKBFNvcnQYFCABKAUSEgoKTmFtZVN0cktleRgVIAEoCRIWCg5S\r\n            aWNoTmFtZVN0cktleRgWIAEoCRIXCg9GYUJhb0Rlc2NTdHJLZXkYFyABKAkS\r\n            FwoPVW5Mb2NrVGlwU3RyS2V5GBggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoInfo), ConfigDataFaBaoInfo.Parser, new string[23]
			{
				"ID", "Type", "SelIcon", "Icon", "BattleIcon", "SmallIcon", "Spine", "ActorSign", "CareerTypes", "DefaultBtName",
				"SoulSlots", "EnchantSlots", "UnlockCondInfoList", "UnlockNeedItems", "CharacterID", "GroupDummy", "LineDummy", "SpneAniName", "Sort", "NameStrKey",
				"RichNameStrKey", "FaBaoDescStrKey", "UnLockTipStrKey"
			}, null, null, null)
		}));
	}
}
