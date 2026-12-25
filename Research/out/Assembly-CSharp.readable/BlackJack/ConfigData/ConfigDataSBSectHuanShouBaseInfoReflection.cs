using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouBaseInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouBaseInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU0JTZWN0SHVhblNob3VCYXNlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i6gIKIENvbmZpZ0RhdGFTQlNlY3RIdWFuU2hv\r\n            dUJhc2VJbmZvEgoKAklEGAIgASgFEhAKCFNlYXNvbklkGAMgASgFEhcKD1Vu\r\n            bG9ja1NlY3RMZXZlbBgEIAEoBRIRCglIZWFkSW1hZ2UYBSABKAkSEwoLSW5o\r\n            ZXJpdFJhdGUYBiADKAUSDgoGQ2hhcklkGAcgASgFEhMKC1N1bW1vblJhbmdl\r\n            GAggASgFEhYKDlN1bW1vbkNvb2xEb3duGAkgASgFEhgKEEluaXRBY3Rpb25Q\r\n            b2ludHMYCiABKAUSEgoKQWN0aW9uQ29zdBgLIAEoBRIXCg9SZXRyZWF0RWZm\r\n            ZWN0SWQYDCABKAUSEgoKTmFtZVN0cktleRgNIAEoCRIZChFBcnJpdmVEZXNj\r\n            MVN0cktleRgOIAEoCRIZChFBcnJpdmVEZXNjMlN0cktleRgPIAEoCRIZChFB\r\n            cnJpdmVEZXNjM1N0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouBaseInfo), ConfigDataSBSectHuanShouBaseInfo.Parser, new string[15]
			{
				"ID", "SeasonId", "UnlockSectLevel", "HeadImage", "InheritRate", "CharId", "SummonRange", "SummonCoolDown", "InitActionPoints", "ActionCost",
				"RetreatEffectId", "NameStrKey", "ArriveDesc1StrKey", "ArriveDesc2StrKey", "ArriveDesc3StrKey"
			}, null, null, null)
		}));
	}
}
