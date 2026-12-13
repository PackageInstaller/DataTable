using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiChallengeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiChallengeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhVGlhbkRpWmhhbkppQ2hhbGxlbmdlTGV2ZWxJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKBBAooQ29uZmlnRGF0YVRpYW5E\n            aVpoYW5KaUNoYWxsZW5nZUxldmVsSW5mbxIKCgJJRBgCIAEoBRIMCgRJY29u\n            GAMgASgJEkoKDUNoYWxsZW5nZVR5cGUYBCABKA4yMy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5UaWFuRGlaaGFuSmlDaGFsbGVuZ2VMZXZlVHlwZRITCgtVbmxv\n            Y2tQcmVJRBgFIAEoBRItCgZCYXR0bGUYBiADKAsyHS5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5JbnRQYWlyEhMKC0FmZml4SWRQb29sGAcgAygFEhMKC0ZpcnN0\n            RW5lcmd5GAggASgFEhYKDkZpcnN0UGxheWVyRXhwGAkgASgFEhQKDEZpcnN0\n            Q2hhckV4cBgKIAEoBRIZChFGaXJzdFJld2FyZERyb3BJZBgLIAEoBRIOCgZF\n            bmVyZ3kYDCABKAUSEQoJUGxheWVyRXhwGA0gASgFEg8KB0NoYXJFeHAYDiAB\n            KAUSFAoMUmV3YXJkRHJvcElkGA8gASgFEhMKC1N3ZWVwRW5lcmd5GBAgASgF\n            EhYKDlN3ZWVwUGxheWVyRXhwGBEgASgFEhkKEVN3ZWVwUmV3YXJkRHJvcElk\n            GBIgASgFEhIKCk5hbWVTdHJLZXkYEyABKAkSEgoKRGVzY1N0cktleRgUIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiChallengeLevelInfo), ConfigDataTianDiZhanJiChallengeLevelInfo.Parser, new string[19]
			{
				"ID", "Icon", "ChallengeType", "UnlockPreID", "Battle", "AffixIdPool", "FirstEnergy", "FirstPlayerExp", "FirstCharExp", "FirstRewardDropId",
				"Energy", "PlayerExp", "CharExp", "RewardDropId", "SweepEnergy", "SweepPlayerExp", "SweepRewardDropId", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
