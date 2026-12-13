using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhTWlzc2lvbkluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIvkEChVDb25maWdEYXRhTWlzc2lvbkluZm8SCgoCSUQYAiABKAUS\n            EAoISXNXZWVrbHkYAyABKAgSGQoRUmVsYXRlZEFjdGl2aXR5SWQYBCABKAUS\n            NgoLTWlzc2lvblR5cGUYBSABKA4yIS5CbGFja0phY2suQ29uZmlnRGF0YS5N\n            aXNzaW9uVHlwZRIPCgdHcm91cElkGAYgASgFEg4KBlNvcnRJZBgHIAEoBRIU\n            CgxJc0NsaWVudEhpZGUYCCABKAgSEgoKSXNBY3RpdmF0ZRgJIAEoBRJDCg5B\n            Y2NlcHRDb25kTGlzdBgKIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLk1p\n            c3Npb25BY2NlcHRDb25kSW5mbxJHChBDb21wbGV0ZUNvbmRMaXN0GAsgAygL\n            Mi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWlzc2lvbkNvbXBsZXRlQ29uZElu\n            Zm8SPAoMR29Ub0Z1bmN0aW9uGAwgASgOMiYuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuR2FtZUZ1bmN0aW9uVHlwZRJBCg1Qb3N0RXZlbnRMaXN0GA0gAygLMiou\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWlzc2lvblBvc3RFdmVudEluZm8SEgoK\n            RHJvcFJld2FyZBgOIAEoBRITCgtMZXZlbFJld2FyZBgPIAEoBRIZChFOb3Zp\n            Y2VTcGVlZFJld2FyZBgQIAEoBRIUCgxTdGFydFRpbWVTdHIYESABKAkSEgoK\n            RW5kVGltZVN0chgSIAEoCRITCgtUaXRsZVN0cktleRgTIAEoCRISCgpEZXNj\n            U3RyS2V5GBQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMissionInfo), ConfigDataMissionInfo.Parser, new string[19]
			{
				"ID", "IsWeekly", "RelatedActivityId", "MissionType", "GroupId", "SortId", "IsClientHide", "IsActivate", "AcceptCondList", "CompleteCondList",
				"GoToFunction", "PostEventList", "DropReward", "LevelReward", "NoviceSpeedReward", "StartTimeStr", "EndTimeStr", "TitleStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
