using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaStarRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaStarRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhVW5yZWFsU2VhU3RhclJld2FyZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlIKIUNvbmZpZ0RhdGFVbnJlYWxTZWFTdGFy\r\n            UmV3YXJkSW5mbxIKCgJJRBgCIAEoBRIRCglTdGFyQ291bnQYAyABKAUSDgoG\r\n            UmV3YXJkGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaStarRewardInfo), ConfigDataUnrealSeaStarRewardInfo.Parser, new string[3] { "ID", "StarCount", "Reward" }, null, null, null)
		}));
	}
}
