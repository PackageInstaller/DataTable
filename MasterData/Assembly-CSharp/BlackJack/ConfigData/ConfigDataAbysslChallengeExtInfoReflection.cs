using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlRXh0SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ixAQKIENvbmZpZ0RhdGFBYnlzc2xDaGFsbGVu\r\n            Z2VFeHRJbmZvEgoKAklEGAIgASgFEhgKEE5ld0hhcmRTdGFydFRpbWUYAyAB\r\n            KAkSPQoQTmV3SGFyZE9wZW5Db25kcxgEIAMoCzIjLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNvbmRpdGlvbkluZm8SGQoRTmV3SGFyZE9wZW5QZXJpb2QYBSAB\r\n            KAUSGAoQTmV3SGFyZEZpcnN0SGFsZhgGIAEoBRIZChFOZXdIYXJkU2Vjb25k\r\n            SGFsZhgHIAEoBRIVCg1Gb3JtYXRpb25Nb2RlGAggASgFEhwKFE5ld0hhcmRE\r\n            YW1hZ2VHcm91cElkGAkgASgFEhsKE05ld0hhcmRTd2VlcEdyb3VwSWQYCiAB\r\n            KAUSFwoPTmV3SGFyZFN3ZWVwTnVtGAsgASgFEjsKDFN3ZWVwUmV3YXJkcxgM\r\n            IAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlN3ZWVwUmV3YXJkSW5mbxI+\r\n            Cg9OZXdIYXJkUmFua1R5cGUYDSABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5SYW5raW5nTGlzdFR5cGUSOwoJTmV3SGFyZEVTGA4gASgOMiguQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuRXF1aXBTZXBhcmF0b3JUeXBlEkYKE0Ryb3BTb2Fs\r\n            UHJldmlld0xpc3QYDyADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5BQ05I\r\n            RHJvcFNvYWxQcmVJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeExtInfo), ConfigDataAbysslChallengeExtInfo.Parser, new string[14]
			{
				"ID", "NewHardStartTime", "NewHardOpenConds", "NewHardOpenPeriod", "NewHardFirstHalf", "NewHardSecondHalf", "FormationMode", "NewHardDamageGroupId", "NewHardSweepGroupId", "NewHardSweepNum",
				"SweepRewards", "NewHardRankType", "NewHardES", "DropSoalPreviewList"
			}, null, null, null)
		}));
	}
}
