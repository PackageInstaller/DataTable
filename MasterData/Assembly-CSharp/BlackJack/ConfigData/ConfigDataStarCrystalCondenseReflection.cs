using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStarCrystalCondenseReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStarCrystalCondenseReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU3RhckNyeXN0YWxDb25kZW5zZS5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8igwIKHUNvbmZpZ0RhdGFTdGFyQ3J5c3RhbENvbmRl\r\n            bnNlEgoKAklEGAIgASgFEjsKCFNsb3RUeXBlGAMgASgOMikuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuU3RhckNyeXN0YWxTbG90VHlwZRIVCg1Db25zdW1lSXRl\r\n            bUlEGAQgASgFEjEKCU5lZWRJdGVtcxgFIAMoCzIeLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkl0ZW1JbmZvEjsKClJhbmRvbVBvb2wYBiADKAsyJy5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5TdGFyQ3J5c3RhbFdlaWdodBISCgpTcGFya2xlQWRk\r\n            GAcgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStarCrystalCondense), ConfigDataStarCrystalCondense.Parser, new string[6] { "ID", "SlotType", "ConsumeItemID", "NeedItems", "RandomPool", "SparkleAdd" }, null, null, null)
		}));
	}
}
