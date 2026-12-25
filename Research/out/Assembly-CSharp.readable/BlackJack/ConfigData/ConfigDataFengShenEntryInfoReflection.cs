using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmVuZ1NoZW5FbnRyeUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIuwCChtDb25maWdEYXRhRmVuZ1NoZW5FbnRyeUluZm8S\r\n            CgoCSUQYAiABKAUSFAoMU3RhcnRSb3VuZElkGAMgASgFEhYKDk9wdGlvbmFs\r\n            Q2hpZWZzGAQgAygFEhsKE01heFNlbGVjdEZhQmFvQ291bnQYBSABKAUSEwoL\r\n            RmFCYW9SdWxlSWQYBiABKAUSEgoKTWlzc2lvbklkcxgHIAMoBRISCgpDdXJy\r\n            ZW5jeUlkGAggASgFEhUKDU1pc3Npb25NYWlsSWQYCSABKAUSJAocVHJhaW5p\r\n            bmdFdmVudFRyaWdnZXJJbnRlcnZhbBgKIAEoBRIZChFUcmFpbmluZ01vcmFs\r\n            ZU1heBgLIAEoBRIgChhSYW5kb21UcmFpbmluZ1NraWxsQ291bnQYDCABKAUS\r\n            IAoYVHJhaW5pbmdJbnN0cnVjdGlvbkNvdW50GA0gASgFEh0KFVRyYWluQXNz\r\n            aXN0VW5sb2NrSW5mbxgOIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenEntryInfo), ConfigDataFengShenEntryInfo.Parser, new string[13]
			{
				"ID", "StartRoundId", "OptionalChiefs", "MaxSelectFaBaoCount", "FaBaoRuleId", "MissionIds", "CurrencyId", "MissionMailId", "TrainingEventTriggerInterval", "TrainingMoraleMax",
				"RandomTrainingSkillCount", "TrainingInstructionCount", "TrainAssistUnlockInfo"
			}, null, null, null)
		}));
	}
}
