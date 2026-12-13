using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlTGV2ZWxJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLZBgoiQ29uZmlnRGF0YUNsaXF1ZUNoYWxs\r\n            ZW5nZUxldmVsSW5mbxIKCgJJRBgCIAEoBRJDCgpDbGlxdWVUeXBlGAMgASgO\r\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVl\r\n            VHlwZRJBCglMZXZlbFR5cGUYBCABKA4yLi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5DbGlxdWVDaGFsbGVuZ2VMZXZlbFR5cGUSDQoFTGV2ZWwYBSABKAUSDwoH\r\n            VUlMZXZlbBgGIAEoBRI3CgpVbmxvY2tDb25kGAcgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIUCgxTdGFydFRpbWVTdHIYCCAB\r\n            KAkSEgoKRW5lcmd5Q29zdBgJIAEoBRIRCglQbGF5ZXJFeHAYCiABKAUSDwoH\r\n            Q2hhckV4cBgLIAEoBRIXCg9GaXJzdFBhc3NEcm9wSWQYDCABKAUSFgoOU3dl\r\n            ZXBQbGF5ZXJFeHAYDSABKAUSFwoPU3dlZXBFbmVyZ3lDb3N0GA4gASgFEhUK\r\n            DVN3ZWVwRHJvcExpc3QYDyADKAUSGQoRU3dlYXBSYXJlRHJvcFJhdGUYECAB\r\n            KAUSFwoPU3dlYXBSYXJlRHJvcElkGBEgASgFEhcKD0NvbGxlY3REcm9wTGlz\r\n            dBgSIAMoBRIbChNDb2xsZWN0UmFyZURyb3BSYXRlGBMgASgFEhkKEUNvbGxl\r\n            Y3RSYXJlRHJvcElkGBQgASgFEhcKD0xpbWl0T3BlbkRyb3BJZBgVIAMoBRIW\r\n            Cg5BY3Rpdml0eURyb3BJZBgWIAMoBRIPCgdFdmVudElkGBcgASgFEhUKDUJh\r\n            dHRsZVNjZW5lSWQYGCABKAUSFgoOQmF0dGxlQXNzaXN0SWQYGSABKAUSEwoL\r\n            SXNCb3NzTGV2ZWwYGiABKAgSFgoOSXNCaWdQYXRoUG9pbnQYGyABKAgSHAoU\r\n            RGlhbG9nQmVmb3JCYXR0bGVlSWQYHCABKAUSGwoTRGlhbG9nQWZ0ZXJCYXR0\r\n            bGVJZBgdIAEoBRIRCglCZ1Jlc1BhdGgYHiABKAkSEgoKTmFtZVN0cktleRgf\r\n            IAEoCRISCgpEZXNjU3RyS2V5GCAgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeLevelInfo), ConfigDataCliqueChallengeLevelInfo.Parser, new string[31]
			{
				"ID", "CliqueType", "LevelType", "Level", "UILevel", "UnlockCond", "StartTimeStr", "EnergyCost", "PlayerExp", "CharExp",
				"FirstPassDropId", "SweepPlayerExp", "SweepEnergyCost", "SweepDropList", "SweapRareDropRate", "SweapRareDropId", "CollectDropList", "CollectRareDropRate", "CollectRareDropId", "LimitOpenDropId",
				"ActivityDropId", "EventId", "BattleSceneId", "BattleAssistId", "IsBossLevel", "IsBigPathPoint", "DialogBeforBattleeId", "DialogAfterBattleId", "BgResPath", "NameStrKey",
				"DescStrKey"
			}, null, null, null)
		}));
	}
}
