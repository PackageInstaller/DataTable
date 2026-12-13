using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenAchieveTypeRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenAchieveTypeRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhU291U2hlbkFjaGlldmVUeXBlUmV3YXJkSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imwEKJkNvbmZpZ0RhdGFTb3VTaGVu\r\n            QWNoaWV2ZVR5cGVSZXdhcmRJbmZvEgoKAklEGAIgASgFEhEKCU5lZWRQb2lu\r\n            dBgDIAEoBRIUCgxSZXdhcmREcm9wSWQYBCABKAUSFAoMUmV3YXJkQ2FyZElE\r\n            GAUgASgFEhIKCk5hbWVTdHJLZXkYBiABKAkSEgoKRGVzY1N0cktleRgHIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenAchieveTypeRewardInfo), ConfigDataSouShenAchieveTypeRewardInfo.Parser, new string[6] { "ID", "NeedPoint", "RewardDropId", "RewardCardID", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
