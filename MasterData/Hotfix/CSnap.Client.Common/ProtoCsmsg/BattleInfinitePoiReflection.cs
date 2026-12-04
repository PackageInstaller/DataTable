using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleInfinitePoiReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleInfinitePoiReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiFtZXNzYWdlL2JhdHRsZV9pbmZpbml0ZV9wb2kucHJvdG8SC3Byb3RvX2Nz" + "bXNnGiBvYmplY3QvYmF0dGxlX2luZmluaXRlX3BvaS5wcm90byKjAgoWU0Nf" + "VXNlckluZmluaXRlUG9pSW5mbxIYChBkYWlseVJld2FyZENvdW50GAIgASgF" + "Ek0KDW1haW5Ub3dlckluZm8YAyADKAsyNi5wcm90b19jc21zZy5TQ19Vc2Vy" + "SW5maW5pdGVQb2lJbmZvLk1haW5Ub3dlckluZm9FbnRyeRISCgpleHBvcnRf" + "ZXhwGAQgASgFEhQKDGV4cG9ydF9sZXZlbBgFIAEoBRIYChBoYXNfZ2FpbmVk" + "X2xldmVsGAYgAygFGlwKEk1haW5Ub3dlckluZm9FbnRyeRILCgNrZXkYASAB" + "KAUSNQoFdmFsdWUYAiABKAsyJi5wcm90b19vYmplY3QuSW5maW5pdGVQb2lN" + "YWluVG93ZXJJbmZvOgI4ASJEChhTQ19VcGRhdGVVc2VyRXhwb3J0TGV2ZWwS" + "EgoKZXhwb3J0X2V4cBgBIAEoBRIUCgxleHBvcnRfbGV2ZWwYAiABKAUiMAoY" + "Q1NfR2FpbkV4cG9ydExldmVsUmV3YXJkEhQKDGV4cG9ydF9sZXZlbBgBIAEo" + "BSK2AQoYU0NfR2FpbkV4cG9ydExldmVsUmV3YXJkEhQKDGV4cG9ydF9sZXZl" + "bBgBIAEoBRJBCgZyZXdhcmQYAiADKAsyMS5wcm90b19jc21zZy5TQ19HYWlu" + "RXhwb3J0TGV2ZWxSZXdhcmQuUmV3YXJkRW50cnkSEgoKZXJyb3JfY29kZRgD" + "IAEoBRotCgtSZXdhcmRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiAB" + "KAM6AjgBQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.BattleInfinitePoiReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(SC_UserInfinitePoiInfo), SC_UserInfinitePoiInfo.Parser, new string[5] { "DailyRewardCount", "MainTowerInfo", "ExportExp", "ExportLevel", "HasGainedLevel" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_UpdateUserExportLevel), SC_UpdateUserExportLevel.Parser, new string[2] { "ExportExp", "ExportLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainExportLevelReward), CS_GainExportLevelReward.Parser, new string[1] { "ExportLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainExportLevelReward), SC_GainExportLevelReward.Parser, new string[3] { "ExportLevel", "Reward", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
