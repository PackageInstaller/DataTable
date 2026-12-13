using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeekRechargeSignInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeekRechargeSignInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhV2Vla1JlY2hhcmdlU2lnbkluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIqMDCh5Db25maWdEYXRhV2Vla1JlY2hhcmdlU2ln\n            bkluZm8SCgoCSUQYAiABKAUSFwoPSXNEZWZhdWx0QWN0aXZlGAMgASgIEjAK\n            CFJld2FyZHMxGAQgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUlu\n            Zm8SMAoIUmV3YXJkczIYBSADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5J\n            dGVtSW5mbxIwCghSZXdhcmRzMxgGIAMoCzIeLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkl0ZW1JbmZvEjAKCFJld2FyZHM0GAcgAygLMh4uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuSXRlbUluZm8SMAoIUmV3YXJkczUYCCADKAsyHi5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIwCghSZXdhcmRzNhgJIAMoCzIeLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEjAKCFJld2FyZHM3GAogAygL\n            Mh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeekRechargeSignInfo), ConfigDataWeekRechargeSignInfo.Parser, new string[9] { "ID", "IsDefaultActive", "Rewards1", "Rewards2", "Rewards3", "Rewards4", "Rewards5", "Rewards6", "Rewards7" }, null, null, null)
		}));
	}
}
