using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOldWorldClassicWeeklyRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOldWorldClassicWeeklyRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhT2xkV29ybGRDbGFzc2ljV2Vla2x5UmV3YXJkSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i6QEKKUNvbmZpZ0RhdGFPbGRX\r\n            b3JsZENsYXNzaWNXZWVrbHlSZXdhcmRJbmZvEgoKAklEGAIgASgFEhMKC1Ry\r\n            ZWFzdXJlQm94GAMgAygFEh0KFVRyZWFzdXJlQm94RW5lcmd5Q29zdBgEIAEo\r\n            BRIcChRUcmVhc3VyZUJveFBsYXllckV4cBgFIAEoBRI0CgxDdXJyZW5jeUxp\r\n            c3QYBiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIVCg1D\r\n            b25zdW1lRW5lcmd5GAcgASgFEhEKCVBsYXllckV4cBgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOldWorldClassicWeeklyRewardInfo), ConfigDataOldWorldClassicWeeklyRewardInfo.Parser, new string[7] { "ID", "TreasureBox", "TreasureBoxEnergyCost", "TreasureBoxPlayerExp", "CurrencyList", "ConsumeEnergy", "PlayerExp" }, null, null, null)
		}));
	}
}
