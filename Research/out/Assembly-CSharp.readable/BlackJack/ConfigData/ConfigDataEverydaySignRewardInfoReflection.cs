using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEverydaySignRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEverydaySignRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRXZlcnlkYXlTaWduUmV3YXJkSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iuQEKIENvbmZpZ0RhdGFFdmVyeWRheVNpZ25S\r\n            ZXdhcmRJbmZvEgoKAklEGAIgASgFEjIKCU1vbnRoVHlwZRgDIAEoDjIfLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLk1vbnRoVHlwZRIQCghTaWduRGF5cxgEIAEo\r\n            BRIuCgZSZXdhcmQYBSADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVt\r\n            SW5mbxITCgtTcGVjaWFsTWFyaxgGIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEverydaySignRewardInfo), ConfigDataEverydaySignRewardInfo.Parser, new string[5] { "ID", "MonthType", "SignDays", "Reward", "SpecialMark" }, null, null, null)
		}));
	}
}
