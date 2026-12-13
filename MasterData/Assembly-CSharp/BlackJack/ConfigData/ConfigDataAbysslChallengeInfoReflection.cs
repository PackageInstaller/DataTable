using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i/QIKHUNvbmZpZ0RhdGFBYnlzc2xDaGFsbGVuZ2VJ\n            bmZvEgoKAklEGAIgASgFEhEKCVN0YXJ0VGltZRgDIAEoCRIPCgdFbmRUaW1l\n            GAQgASgJEhIKCkhhcmRDbG9zZWQYBSABKAgSDgoGUmFua0xTGAYgAygFEkEK\n            Dk5vcm1hbE9wZW5JbmZvGAcgAygLMikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            QWJ5c3NsTGV2ZWxPcGVuSW5mbxIVCg1IYXJkU3RhcnRUaW1lGAggASgJEhQK\n            DEhhcmRPcGVuTGlzdBgJIAMoBRIXCg9IYXJkT3BlblBlcmlvbmQYCiABKAUS\n            HAoUSGFyZFJhbmRvbUFmZml4TGlzdDEYCyADKAUSHAoUSGFyZFJhbmRvbUFm\n            Zml4TGlzdDIYDCADKAUSFQoNU3dlZXBMaW1pdE51bRgNIAEoBRIXCg9Td2Vl\n            cEluaXRpYWxOdW0YDiABKAUSEwoLU3dlZXBBZGROdW0YDyABKAViBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeInfo), ConfigDataAbysslChallengeInfo.Parser, new string[14]
			{
				"ID", "StartTime", "EndTime", "HardClosed", "RankLS", "NormalOpenInfo", "HardStartTime", "HardOpenList", "HardOpenPeriond", "HardRandomAffixList1",
				"HardRandomAffixList2", "SweepLimitNum", "SweepInitialNum", "SweepAddNum"
			}, null, null, null)
		}));
	}
}
