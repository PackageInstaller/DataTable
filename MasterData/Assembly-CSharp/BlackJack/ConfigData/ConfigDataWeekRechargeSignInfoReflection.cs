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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhV2Vla1JlY2hhcmdlU2lnbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqMDCh5Db25maWdEYXRhV2Vla1JlY2hhcmdlU2ln\r\n            bkluZm8SCgoCSUQYAiABKAUSFwoPSXNEZWZhdWx0QWN0aXZlGAMgASgIEjAK\r\n            CFJld2FyZHMxGAQgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUlu\r\n            Zm8SMAoIUmV3YXJkczIYBSADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5J\r\n            dGVtSW5mbxIwCghSZXdhcmRzMxgGIAMoCzIeLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkl0ZW1JbmZvEjAKCFJld2FyZHM0GAcgAygLMh4uQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuSXRlbUluZm8SMAoIUmV3YXJkczUYCCADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIwCghSZXdhcmRzNhgJIAMoCzIeLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEjAKCFJld2FyZHM3GAogAygL\r\n            Mh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeekRechargeSignInfo), ConfigDataWeekRechargeSignInfo.Parser, new string[9] { "ID", "IsDefaultActive", "Rewards1", "Rewards2", "Rewards3", "Rewards4", "Rewards5", "Rewards6", "Rewards7" }, null, null, null)
		}));
	}
}
