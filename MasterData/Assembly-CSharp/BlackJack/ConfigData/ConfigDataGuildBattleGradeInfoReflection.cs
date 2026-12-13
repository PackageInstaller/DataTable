using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattleGradeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattleGradeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhR3VpbGRCYXR0bGVHcmFkZUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIuEBCh5Db25maWdEYXRhR3VpbGRCYXR0bGVHcmFk\n            ZUluZm8SCgoCSUQYAiABKAUSNQoFR3JhZGUYAyABKA4yJi5CbGFja0phY2su\n            Q29uZmlnRGF0YS5HdWlsZEJhdHRsZUdyYWRlEhEKCVN0YXJMaW1pdBgEIAEo\n            BRIZChFHcmFkZVByb3RlY3RUaW1lcxgFIAEoBRIUCgxOb3RBcHBseVN0YXIY\n            BiABKAUSEwoLQmFsYW5jZUxpc3QYByADKAUSDwoHUmVzUGF0aBgIIAEoCRIS\n            CgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattleGradeInfo), ConfigDataGuildBattleGradeInfo.Parser, new string[8] { "ID", "Grade", "StarLimit", "GradeProtectTimes", "NotApplyStar", "BalanceList", "ResPath", "NameStrKey" }, null, null, null)
		}));
	}
}
