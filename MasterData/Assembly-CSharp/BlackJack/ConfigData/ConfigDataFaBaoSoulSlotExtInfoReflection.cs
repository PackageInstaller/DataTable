using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoSoulSlotExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoSoulSlotExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhRmFCYW9Tb3VsU2xvdEV4dEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIsADCh5Db25maWdEYXRhRmFCYW9Tb3VsU2xvdEV4\n            dEluZm8SCgoCSUQYAiABKAUSNQoIU2xvdFR5cGUYAyABKA4yIy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5GYUJhb1NvdWxUeXBlEjwKD1ByZUNvbmRJbmZvTGlz\n            dBgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkZhQmFvQ29uZEluZm8S\n            GAoQVW5sb2NrU2tpbGxQb2ludBgFIAEoBRI3Cg9VbmxvY2tOZWVkSXRlbXMY\n            BiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxJFChNQb2lu\n            dFByb3BlcnRpZXNMaXN0GAcgAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            Q29tbW9uUHJvcGVydHlJbmZvEhUKDVBvaW50QXNzaXN0SWQYCCABKAUSOQoK\n            TGluYmFvVHlwZRgJIAMoDjIlLkJsYWNrSmFjay5Db25maWdEYXRhLkZhQmFv\n            TGluYmFvVHlwZRIWCg5TbG90RGVzY1N0cktleRgKIAEoCRIZChFQcmVDb25k\n            SW5mb1N0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoSoulSlotExtInfo), ConfigDataFaBaoSoulSlotExtInfo.Parser, new string[10] { "ID", "SlotType", "PreCondInfoList", "UnlockSkillPoint", "UnlockNeedItems", "PointPropertiesList", "PointAssistId", "LinbaoType", "SlotDescStrKey", "PreCondInfoStrKey" }, null, null, null)
		}));
	}
}
