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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlTGV2ZWxJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLZBgoiQ29uZmlnRGF0YUNsaXF1ZUNoYWxs\n            ZW5nZUxldmVsSW5mbxIKCgJJRBgCIAEoBRJDCgpDbGlxdWVUeXBlGAMgASgO\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVl\n            VHlwZRJBCglMZXZlbFR5cGUYBCABKA4yLi5CbGFja0phY2suQ29uZmlnRGF0\n            YS5DbGlxdWVDaGFsbGVuZ2VMZXZlbFR5cGUSDQoFTGV2ZWwYBSABKAUSDwoH\n            VUlMZXZlbBgGIAEoBRI3CgpVbmxvY2tDb25kGAcgAygLMiMuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIUCgxTdGFydFRpbWVTdHIYCCAB\n            KAkSEgoKRW5lcmd5Q29zdBgJIAEoBRIRCglQbGF5ZXJFeHAYCiABKAUSDwoH\n            Q2hhckV4cBgLIAEoBRIXCg9GaXJzdFBhc3NEcm9wSWQYDCABKAUSFgoOU3dl\n            ZXBQbGF5ZXJFeHAYDSABKAUSFwoPU3dlZXBFbmVyZ3lDb3N0GA4gASgFEhUK\n            DVN3ZWVwRHJvcExpc3QYDyADKAUSGQoRU3dlYXBSYXJlRHJvcFJhdGUYECAB\n            KAUSFwoPU3dlYXBSYXJlRHJvcElkGBEgASgFEhcKD0NvbGxlY3REcm9wTGlz\n            dBgSIAMoBRIbChNDb2xsZWN0UmFyZURyb3BSYXRlGBMgASgFEhkKEUNvbGxl\n            Y3RSYXJlRHJvcElkGBQgASgFEhcKD0xpbWl0T3BlbkRyb3BJZBgVIAMoBRIW\n            Cg5BY3Rpdml0eURyb3BJZBgWIAMoBRIPCgdFdmVudElkGBcgASgFEhUKDUJh\n            dHRsZVNjZW5lSWQYGCABKAUSFgoOQmF0dGxlQXNzaXN0SWQYGSABKAUSEwoL\n            SXNCb3NzTGV2ZWwYGiABKAgSFgoOSXNCaWdQYXRoUG9pbnQYGyABKAgSHAoU\n            RGlhbG9nQmVmb3JCYXR0bGVlSWQYHCABKAUSGwoTRGlhbG9nQWZ0ZXJCYXR0\n            bGVJZBgdIAEoBRIRCglCZ1Jlc1BhdGgYHiABKAkSEgoKTmFtZVN0cktleRgf\n            IAEoCRISCgpEZXNjU3RyS2V5GCAgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
