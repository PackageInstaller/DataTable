using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDiceTableRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDiceTableRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhRGljZVRhYmxlUmV3YXJkSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ieAodQ29uZmlnRGF0YURpY2VUYWJsZVJld2FyZElu\n            Zm8SCgoCSUQYAiABKAUSDgoGUmV3YXJkGAMgASgFEhMKC0lzTHVja3lJdGVt\n            GAQgASgFEhMKC09wZXJhdGlvbklEGAUgASgFEhEKCVNsb3RJbmRleBgGIAEo\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDiceTableRewardInfo), ConfigDataDiceTableRewardInfo.Parser, new string[5] { "ID", "Reward", "IsLuckyItem", "OperationID", "SlotIndex" }, null, null, null)
		}));
	}
}
