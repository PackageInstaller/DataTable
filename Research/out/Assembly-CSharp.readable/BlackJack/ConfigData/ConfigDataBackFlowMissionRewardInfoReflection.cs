using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowMissionRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowMissionRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQmFja0Zsb3dNaXNzaW9uUmV3YXJkSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8icQojQ29uZmlnRGF0YUJhY2tGbG93TWlz\r\n            c2lvblJld2FyZEluZm8SCgoCSUQYAiABKAUSFgoOQmFja0Zsb3dQb2ludHMY\r\n            AyADKAUSEgoKRHJvcFJld2FyZBgEIAMoBRISCgpCYWNrRmxvd0lEGAUgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowMissionRewardInfo), ConfigDataBackFlowMissionRewardInfo.Parser, new string[4] { "ID", "BackFlowPoints", "DropReward", "BackFlowID" }, null, null, null)
		}));
	}
}
