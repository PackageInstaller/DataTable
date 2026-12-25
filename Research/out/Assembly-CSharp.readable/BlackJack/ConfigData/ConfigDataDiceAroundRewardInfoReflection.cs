using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDiceAroundRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDiceAroundRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRGljZUFyb3VuZFJld2FyZEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImEKHkNvbmZpZ0RhdGFEaWNlQXJvdW5kUmV3YXJk\r\n            SW5mbxIKCgJJRBgCIAEoBRIOCgZBcm91bmQYAyABKAUSDgoGUmV3YXJkGAQg\r\n            ASgFEhMKC09wZXJhdGlvbklEGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDiceAroundRewardInfo), ConfigDataDiceAroundRewardInfo.Parser, new string[4] { "ID", "Around", "Reward", "OperationID" }, null, null, null)
		}));
	}
}
