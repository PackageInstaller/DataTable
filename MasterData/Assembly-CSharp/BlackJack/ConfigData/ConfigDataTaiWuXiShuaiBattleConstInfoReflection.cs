using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiBattleConstInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiBattleConstInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpQmF0dGxlQ29uc3RJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLNAwolQ29uZmlnRGF0YVRhaVd1WGlT\r\n            aHVhaUJhdHRsZUNvbnN0SW5mbxIKCgJJRBgCIAEoBRISCgpNYXRjaENvdW50\r\n            GAMgASgFEhgKEFdpbkNvdW50VG9GaW5pc2gYBCABKAUSGAoQRGFtYWdlTXVs\r\n            dGlwbGllchgFIAEoBRIQCghNYXhSb3VuZBgGIAEoBRIUCgxNYXhTdGVwQ291\r\n            bnQYByABKAUSGwoTQm90aFRyYXNoV2luUGVyY2VudBgIIAEoBRIlCh1HcmFk\r\n            ZUdhcFdpdGhvdXRGaWdodFRocmVzaG9sZBgJIAEoBRIrCiNHcmFkZUdhcFdp\r\n            dGhvdXRGaWdodFBlcmNlbnRQZXJHcmFkZRgKIAEoBRIdChVIaWdoVmlnb3JG\r\n            aXJzdFBlcmNlbnQYCyABKAUSHgoWRXF1YWxWaWdvckZpcnN0UGVyY2VudBgM\r\n            IAEoBRIjChtDb3VudGVyUGVyY2VudERlY2F5UGVyVGltZXMYDSABKAUSHQoV\r\n            SW5qdXJ5UHJvcGVydHlQZXJjZW50GA4gASgFEhsKE0luanVyeVByb3BlcnR5\r\n            VmFsdWUYDyABKAUSFwoPSW5qdXJ5SHBTcFZhbHVlGBAgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiBattleConstInfo), ConfigDataTaiWuXiShuaiBattleConstInfo.Parser, new string[15]
			{
				"ID", "MatchCount", "WinCountToFinish", "DamageMultiplier", "MaxRound", "MaxStepCount", "BothTrashWinPercent", "GradeGapWithoutFightThreshold", "GradeGapWithoutFightPercentPerGrade", "HighVigorFirstPercent",
				"EqualVigorFirstPercent", "CounterPercentDecayPerTimes", "InjuryPropertyPercent", "InjuryPropertyValue", "InjuryHpSpValue"
			}, null, null, null)
		}));
	}
}
