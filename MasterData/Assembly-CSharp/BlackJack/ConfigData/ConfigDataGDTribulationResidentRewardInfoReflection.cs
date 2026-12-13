using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationResidentRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationResidentRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhR0RUcmlidWxhdGlvblJlc2lkZW50UmV3YXJkSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imAEKKUNvbmZpZ0RhdGFHRFRy\r\n            aWJ1bGF0aW9uUmVzaWRlbnRSZXdhcmRJbmZvEgoKAklEGAIgASgFEg8KB0Vu\r\n            dHJ5SWQYAyABKAUSFAoMUmV3YXJkSXRlbUlkGAQgASgFEhUKDUJpbmRMZXZl\r\n            bExpc3QYBSADKAUSDQoFTGV2ZWwYBiABKAUSEgoKRGVzY1N0cktleRgHIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationResidentRewardInfo), ConfigDataGDTribulationResidentRewardInfo.Parser, new string[6] { "ID", "EntryId", "RewardItemId", "BindLevelList", "Level", "DescStrKey" }, null, null, null)
		}));
	}
}
