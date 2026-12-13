using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaRankRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaRankRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQXJlbmFSYW5rUmV3YXJkSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8idAodQ29uZmlnRGF0YUFyZW5hUmFua1Jld2FyZElu\n            Zm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRIQCghIaWdoUmFuaxgEIAEo\n            BRIPCgdMb3dSYW5rGAUgASgFEhYKDk1haWxUZW1wbGF0ZUlkGAYgASgFYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaRankRewardInfo), ConfigDataArenaRankRewardInfo.Parser, new string[5] { "ID", "Name", "HighRank", "LowRank", "MailTemplateId" }, null, null, null)
		}));
	}
}
