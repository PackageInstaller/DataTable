using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenRoundInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenRoundInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmVuZ1NoZW5Sb3VuZEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIpwDChtDb25maWdEYXRhRmVuZ1NoZW5Sb3VuZEluZm8S\r\n            CgoCSUQYAiABKAUSEwoLTmV4dFJvdW5kSWQYAyABKAUSPQoQVW5sb2NrQ29u\r\n            ZGl0aW9ucxgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlv\r\n            bkluZm8SFQoNSW5pdFRlYW1MZXZlbBgFIAEoBRIQCghJbml0U3RhchgGIAEo\r\n            BRIXCg9Jc1NpeFNraWxsUG9pbnQYByABKAgSIAoYSW5pdFRyYWluaW5nSW5z\r\n            dHJ1Y3Rpb25zGAggAygFEhYKDkxvb3BJbml0TW9yYWxlGAkgASgFEhQKDERh\r\n            aWx5QWRkR29sZBgKIAEoBRIUCgxNYXhMb29wQ291bnQYCyABKAUSGwoTVHJh\r\n            aW5pbmdFdmVudFBvb2xJZBgMIAEoBRIVCg1Qcm9wZXJ0eUdyYWRlGA0gAygF\r\n            EhgKEFVubG9ja0Rlc2NTdHJLZXkYDiABKAkSEgoKRGVzY1N0cktleRgPIAEo\r\n            CRITCgtUaXRsZVN0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenRoundInfo), ConfigDataFengShenRoundInfo.Parser, new string[15]
			{
				"ID", "NextRoundId", "UnlockConditions", "InitTeamLevel", "InitStar", "IsSixSkillPoint", "InitTrainingInstructions", "LoopInitMorale", "DailyAddGold", "MaxLoopCount",
				"TrainingEventPoolId", "PropertyGrade", "UnlockDescStrKey", "DescStrKey", "TitleStrKey"
			}, null, null, null)
		}));
	}
}
