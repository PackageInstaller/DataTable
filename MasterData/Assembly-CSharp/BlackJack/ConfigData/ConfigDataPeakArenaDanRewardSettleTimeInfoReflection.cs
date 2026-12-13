using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaDanRewardSettleTimeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaDanRewardSettleTimeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhUGVha0FyZW5hRGFuUmV3YXJkU2V0dGxlVGltZUluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvInYKKkNvbmZpZ0RhdGFQZWFr\n            QXJlbmFEYW5SZXdhcmRTZXR0bGVUaW1lSW5mbxIKCgJJRBgCIAEoBRIMCgRE\n            ZXNjGAMgASgJEhcKD1NldHRsZVN0YXJ0VGltZRgEIAEoBRIVCg1TZXR0bGVF\n            bmRUaW1lGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaDanRewardSettleTimeInfo), ConfigDataPeakArenaDanRewardSettleTimeInfo.Parser, new string[4] { "ID", "Desc", "SettleStartTime", "SettleEndTime" }, null, null, null)
		}));
	}
}
