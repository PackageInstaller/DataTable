using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhVW5yZWFsU2VhTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byLfBAocQ29uZmlnRGF0YVVucmVhbFNlYUxldmVsSW5m\n            bxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEgwKBE5leHQYBCAB\n            KAUSFgoORGlhbG9nQmVmb3JlSWQYBSABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgG\n            IAEoBRIaChJGaXJzdEVuZXJneVN1Y2Nlc3MYByABKAUSFQoNRW5lcmd5U3Vj\n            Y2VzcxgIIAEoBRISCgpFbmVyZ3lGYWlsGAkgASgFEhUKDUJhdHRsZVNjZW5l\n            SWQYCiABKAUSFAoMRmlyc3RDaGFyRXhwGAsgASgFEg8KB0NoYXJFeHAYDCAB\n            KAUSFgoORmlyc3RQbGF5ZXJFeHAYDSABKAUSEQoJUGxheWVyRXhwGA4gASgF\n            Eg4KBkRyb3BJZBgPIAEoBRIZChFGaXJzdFJld2FyZERyb3BJZBgQIAEoBRIf\n            ChdDb21tb25GaXJzdFJld2FyZERyb3BJZBgRIAEoBRIRCglMb29wU3RhZ2UY\n            EiABKAgSDgoGSXRlbUlkGBMgASgFEgwKBEJ1ZmYYFCADKAUSLQoCVUkYFSAB\n            KA4yIS5CbGFja0phY2suQ29uZmlnRGF0YS5VbnJlYWxTZWFVSRIXCg9DdXRJ\n            blZpZGVvQmVmSWQYFiABKAUSFAoMQ3V0SW5WaWRlb0lkGBcgASgFEkMKCFNo\n            b3dUeXBlGBggASgOMjEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVW5yZWFsU2Vh\n            TGV2ZWxJbmZvdFNob3dUeXBlEhIKCkRlc2NTdHJLZXkYGSABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaLevelInfo), ConfigDataUnrealSeaLevelInfo.Parser, new string[24]
			{
				"ID", "VersionTag", "Next", "DialogBeforeId", "DialogAfterId", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "BattleSceneId", "FirstCharExp",
				"CharExp", "FirstPlayerExp", "PlayerExp", "DropId", "FirstRewardDropId", "CommonFirstRewardDropId", "LoopStage", "ItemId", "Buff", "UI",
				"CutInVideoBefId", "CutInVideoId", "ShowType", "DescStrKey"
			}, null, null, null)
		}));
	}
}
