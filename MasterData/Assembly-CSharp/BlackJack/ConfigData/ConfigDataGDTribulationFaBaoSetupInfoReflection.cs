using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationFaBaoSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationFaBaoSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhR0RUcmlidWxhdGlvbkZhQmFvU2V0dXBJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLTAgolQ29uZmlnRGF0YUdEVHJpYnVs\r\n            YXRpb25GYUJhb1NldHVwSW5mbxIKCgJJRBgCIAEoBRIPCgdGYUJhb0lkGAMg\r\n            ASgFEhQKDEZhQmFvU2xvdElkcxgEIAMoBRIYChBGYUJhb1N0cmVuZ3RoSWRz\r\n            GAUgAygFEhMKC0ZhQmFvUnVsZUlkGAYgASgFEhcKD1Nsb3RQb2ludEl0ZW1J\r\n            ZBgHIAEoBRIbChNTdHJlbmd0aFBvaW50SXRlbUlkGAggASgFEhYKDkluaXRG\r\n            YUJhb0xldmVsGAkgASgFEhoKEkdpdmVGYUJhb0xldmVsU3RlcBgKIAEoBRIW\r\n            Cg5HaXZlRmFCYW9MZXZlbBgLIAEoBRIbChNHaXZlRmFCYW9MZXZlbFdlZWtz\r\n            GAwgASgFEhQKDEZhQmFvRXh0Q2hhchgNIAMoBRITCgtGYUJhb0l0ZW1JZBgO\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationFaBaoSetupInfo), ConfigDataGDTribulationFaBaoSetupInfo.Parser, new string[13]
			{
				"ID", "FaBaoId", "FaBaoSlotIds", "FaBaoStrengthIds", "FaBaoRuleId", "SlotPointItemId", "StrengthPointItemId", "InitFaBaoLevel", "GiveFaBaoLevelStep", "GiveFaBaoLevel",
				"GiveFaBaoLevelWeeks", "FaBaoExtChar", "FaBaoItemId"
			}, null, null, null)
		}));
	}
}
