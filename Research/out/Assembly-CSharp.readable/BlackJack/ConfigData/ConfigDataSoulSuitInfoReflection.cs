using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhU291bFN1aXRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKBBAoWQ29uZmlnRGF0YVNvdWxTdWl0SW5mbxIKCgJJRBgCIAEo\r\n            BRINCgVHcm91cBgDIAEoBRIsCgZSYXJpdHkYBCABKA4yHC5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5SYXJpdHkSDwoHU291bElkcxgFIAMoBRISCgpUd29CdWZm\r\n            SWRzGAYgAygFEj8KDVR3b1Byb3BlcnRpZXMYByADKAsyKC5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5Db21tb25Qcm9wZXJ0eUluZm8SFgoOVHdvQmF0dGxlUG93\r\n            ZXIYCCABKAUSFAoMVGhyZWVCdWZmSWRzGAkgAygFEkEKD1RocmVlUHJvcGVy\r\n            dGllcxgKIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3Bl\r\n            cnR5SW5mbxIYChBUaHJlZUJhdHRsZVBvd2VyGAsgASgFEhQKDFNvcnRQcmlv\r\n            cml0eRgMIAEoBRIQCghDYXRlZ29yeRgNIAEoBRIMCgRJY29uGA4gASgJEg4K\r\n            BklzSGlkZRgPIAEoCBIRCglTbWFsbEljb24YECABKAkSEgoKTmFtZVN0cktl\r\n            eRgRIAEoCRISCgpEZXNjU3RyS2V5GBIgASgJEhQKDFR3ZURlc1N0cktleRgT\r\n            IAEoCRIWCg5UaHJlZURlc1N0cktleRgUIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuitInfo), ConfigDataSoulSuitInfo.Parser, new string[19]
			{
				"ID", "Group", "Rarity", "SoulIds", "TwoBuffIds", "TwoProperties", "TwoBattlePower", "ThreeBuffIds", "ThreeProperties", "ThreeBattlePower",
				"SortPriority", "Category", "Icon", "IsHide", "SmallIcon", "NameStrKey", "DescStrKey", "TweDesStrKey", "ThreeDesStrKey"
			}, null, null, null)
		}));
	}
}
