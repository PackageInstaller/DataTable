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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhU291bFN1aXRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKBBAoWQ29uZmlnRGF0YVNvdWxTdWl0SW5mbxIKCgJJRBgCIAEo\n            BRINCgVHcm91cBgDIAEoBRIsCgZSYXJpdHkYBCABKA4yHC5CbGFja0phY2su\n            Q29uZmlnRGF0YS5SYXJpdHkSDwoHU291bElkcxgFIAMoBRISCgpUd29CdWZm\n            SWRzGAYgAygFEj8KDVR3b1Byb3BlcnRpZXMYByADKAsyKC5CbGFja0phY2su\n            Q29uZmlnRGF0YS5Db21tb25Qcm9wZXJ0eUluZm8SFgoOVHdvQmF0dGxlUG93\n            ZXIYCCABKAUSFAoMVGhyZWVCdWZmSWRzGAkgAygFEkEKD1RocmVlUHJvcGVy\n            dGllcxgKIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3Bl\n            cnR5SW5mbxIYChBUaHJlZUJhdHRsZVBvd2VyGAsgASgFEhQKDFNvcnRQcmlv\n            cml0eRgMIAEoBRIQCghDYXRlZ29yeRgNIAEoBRIMCgRJY29uGA4gASgJEg4K\n            BklzSGlkZRgPIAEoCBIRCglTbWFsbEljb24YECABKAkSEgoKTmFtZVN0cktl\n            eRgRIAEoCRISCgpEZXNjU3RyS2V5GBIgASgJEhQKDFR3ZURlc1N0cktleRgT\n            IAEoCRIWCg5UaHJlZURlc1N0cktleRgUIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
