using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHalloweenLevelGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHalloweenLevelGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhSGFsbG93ZWVuTGV2ZWxHcm91cC5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ifwodQ29uZmlnRGF0YUhhbGxvd2VlbkxldmVsR3Jv\n            dXASCgoCSUQYAiABKAUSDgoGUmV3YXJkGAMgASgFEhMKC1Jld2FyZF9JY29u\n            GAQgASgJEhIKCk5hbWVTdHJLZXkYBSABKAkSGQoRUmV3YXJkX0luZm9TdHJL\n            ZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHalloweenLevelGroup), ConfigDataHalloweenLevelGroup.Parser, new string[5] { "ID", "Reward", "Reward_Icon", "NameStrKey", "Reward_InfoStrKey" }, null, null, null)
		}));
	}
}
