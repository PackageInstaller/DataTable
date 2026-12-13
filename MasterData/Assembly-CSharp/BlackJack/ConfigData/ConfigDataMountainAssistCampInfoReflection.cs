using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainAssistCampInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainAssistCampInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhTW91bnRhaW5Bc3Npc3RDYW1wSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ikAEKIENvbmZpZ0RhdGFNb3VudGFpbkFzc2lz\r\n            dENhbXBJbmZvEgoKAklEGAIgASgFEhAKCEFzc2lzdElkGAMgASgFEhIKClRv\r\n            QXR0YWNrZXIYBCABKAgSEgoKVG9EZWZlbmRlchgFIAEoCBISCgpOYW1lU3Ry\r\n            S2V5GAYgASgJEhIKCkRlc2NTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainAssistCampInfo), ConfigDataMountainAssistCampInfo.Parser, new string[6] { "ID", "AssistId", "ToAttacker", "ToDefender", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
