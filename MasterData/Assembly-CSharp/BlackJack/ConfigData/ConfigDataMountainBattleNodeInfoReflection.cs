using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainBattleNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainBattleNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhTW91bnRhaW5CYXR0bGVOb2RlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ixAEKIENvbmZpZ0RhdGFNb3VudGFpbkJhdHRs\r\n            ZU5vZGVJbmZvEgoKAklEGAIgASgFEjoKBFR5cGUYAyABKA4yLC5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5Nb3VudGFpbkJhdHRsZU5vZGVUeXBlEg0KBUxldmVs\r\n            GAQgASgFEg4KBlJld2FyZBgFIAEoBRISCgpGcmVlUmV3YXJkGAYgASgFEhQK\r\n            DEV4dG9ydFJld2FyZBgHIAEoBRIPCgdSZXNQYXRoGAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainBattleNodeInfo), ConfigDataMountainBattleNodeInfo.Parser, new string[7] { "ID", "Type", "Level", "Reward", "FreeReward", "ExtortReward", "ResPath" }, null, null, null)
		}));
	}
}
