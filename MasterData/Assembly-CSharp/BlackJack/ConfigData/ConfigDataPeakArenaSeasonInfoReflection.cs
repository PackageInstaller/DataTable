using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhUGVha0FyZW5hU2Vhc29uSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i9ggKHUNvbmZpZ0RhdGFQZWFrQXJlbmFTZWFzb25J\r\n            bmZvEgoKAklEGAIgASgFEhgKEFBsYXlPZmZTZWFzb25OdW0YAyABKAUSEgoK\r\n            U2Vhc29uU2tpbhgEIAEoBRIYChBTa2luVW5sb2NrSXRlbUlkGAUgASgFEhUK\r\n            DURhaWx5QWZrUmFuZ2UYBiABKAUSDwoHQWZrVGltZRgHIAEoBRIRCglTU1JO\r\n            dW1iZXIYCCABKAUSEAoIU1JOdW1iZXIYCSABKAUSFQoNTWVyY2VuYXJ5RHJv\r\n            cBgKIAEoBRIVCg1NYXhUZWFtTWVtYmVyGAsgASgFEhsKE01heEJhY2t1cFRl\r\n            YW1NZW1iZXIYDCABKAUSFAoMTWF4TWVyY2VuYXJ5GA0gASgFEhsKE011bHRp\r\n            cGxlTWF0Y2hJc09wZW4YDiABKAgSGQoRTXVsdGlwbGVOZWVkR3JhZGUYDyAB\r\n            KAUSGgoST2xkV29ybGRNb2RlSXNPcGVuGBAgASgIEhYKDlBsdXNNb2RlSXNP\r\n            cGVuGBEgASgIEhkKEVBsdXNNYXhUZWFtTWVtYmVyGBIgASgFEhYKDlBvaW50\r\n            UmFjZVdlZWtzGBMgASgFEhcKD1NlYXNvblN0YXJ0VGltZRgUIAEoCRIYChBT\r\n            ZWFzb25GaW5pc2hUaW1lGBUgASgJEhEKCUlzSW5oZXJpdBgWIAEoCBIWCg5N\r\n            YXRjaFN0YXJ0VGltZRgXIAEoCRIXCg9NYXRjaEZpbmlzaFRpbWUYGCABKAkS\r\n            GQoRT2xkV29ybGROZWVkR3JhZGUYGSABKAUSFQoNUGx1c05lZWRHcmFkZRga\r\n            IAEoBRIZChFQbGF5T2ZmUmV3YXJkVGltZRgbIAEoCRIbChNQbGF5T2ZmMjU2\r\n            U3RhcnRUaW1lGBwgASgJEhsKE1BsYXlPZmYxMjhTdGFydFRpbWUYHSABKAkS\r\n            GgoSUGxheU9mZjY0U3RhcnRUaW1lGB4gASgJEhoKElBsYXlPZmYzMlN0YXJ0\r\n            VGltZRgfIAEoCRIaChJQbGF5T2ZmMTZTdGFydFRpbWUYICABKAkSGQoRUGxh\r\n            eU9mZjhTdGFydFRpbWUYISABKAkSGQoRUGxheU9mZjRTdGFydFRpbWUYIiAB\r\n            KAkSGQoRUGxheU9mZjJTdGFydFRpbWUYIyABKAkSHwoXUGxheU9mZjI1NkJh\r\n            dHRsZXNOdW1iZXIYJCABKAUSHwoXUGxheU9mZjEyOEJhdHRsZXNOdW1iZXIY\r\n            JSABKAUSHgoWUGxheU9mZjY0QmF0dGxlc051bWJlchgmIAEoBRIeChZQbGF5\r\n            T2ZmMzJCYXR0bGVzTnVtYmVyGCcgASgFEh4KFlBsYXlPZmYxNkJhdHRsZXNO\r\n            dW1iZXIYKCABKAUSHQoVUGxheU9mZjhCYXR0bGVzTnVtYmVyGCkgASgFEh0K\r\n            FVBsYXlPZmY0QmF0dGxlc051bWJlchgqIAEoBRIdChVQbGF5T2ZmMkJhdHRs\r\n            ZXNOdW1iZXIYKyABKAUSEgoKRGVzY1N0cktleRgsIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaSeasonInfo), ConfigDataPeakArenaSeasonInfo.Parser, new string[43]
			{
				"ID", "PlayOffSeasonNum", "SeasonSkin", "SkinUnlockItemId", "DailyAfkRange", "AfkTime", "SSRNumber", "SRNumber", "MercenaryDrop", "MaxTeamMember",
				"MaxBackupTeamMember", "MaxMercenary", "MultipleMatchIsOpen", "MultipleNeedGrade", "OldWorldModeIsOpen", "PlusModeIsOpen", "PlusMaxTeamMember", "PointRaceWeeks", "SeasonStartTime", "SeasonFinishTime",
				"IsInherit", "MatchStartTime", "MatchFinishTime", "OldWorldNeedGrade", "PlusNeedGrade", "PlayOffRewardTime", "PlayOff256StartTime", "PlayOff128StartTime", "PlayOff64StartTime", "PlayOff32StartTime",
				"PlayOff16StartTime", "PlayOff8StartTime", "PlayOff4StartTime", "PlayOff2StartTime", "PlayOff256BattlesNumber", "PlayOff128BattlesNumber", "PlayOff64BattlesNumber", "PlayOff32BattlesNumber", "PlayOff16BattlesNumber", "PlayOff8BattlesNumber",
				"PlayOff4BattlesNumber", "PlayOff2BattlesNumber", "DescStrKey"
			}, null, null, null)
		}));
	}
}
