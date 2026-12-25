using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldPerformanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldPerformanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFBlcmZvcm1hbmNlSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8izgEKKUNvbmZpZ0RhdGFNYWpv\r\n            ckJhdHRsZUZpZWxkUGVyZm9ybWFuY2VJbmZvEgoKAklEGAIgASgFEg8KB0Vu\r\n            dHJ5SWQYAyABKAUSDwoHR3JvdXBJZBgEIAEoBRIUCgxSZXdhcmREcm9wSWQY\r\n            BSABKAUSEgoKRmFtZUluZm9JZBgGIAEoBRIXCg9UdW5lVGl0bGVJbmZvSWQY\r\n            ByABKAUSEwoLVGl0bGVTdHJLZXkYCCABKAkSGwoTVW5sb2NrQ29udGVudFN0\r\n            cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldPerformanceInfo), ConfigDataMajorBattleFieldPerformanceInfo.Parser, new string[8] { "ID", "EntryId", "GroupId", "RewardDropId", "FameInfoId", "TuneTitleInfoId", "TitleStrKey", "UnlockContentStrKey" }, null, null, null)
		}));
	}
}
