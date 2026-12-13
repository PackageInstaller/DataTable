using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWuDaoCupProsperityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWuDaoCupProsperityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhV3VEYW9DdXBQcm9zcGVyaXR5SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8ingEKIENvbmZpZ0RhdGFXdURhb0N1cFByb3Nw\n            ZXJpdHlJbmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEhEKCUFzc2lz\n            dElkcxgEIAMoBRI4CgdSZXdhcmRzGAUgAygLMicuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuV0RDUHJvcFJld2FyZEluZm8SEgoKTmFtZVN0cktleRgGIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWuDaoCupProsperityInfo), ConfigDataWuDaoCupProsperityInfo.Parser, new string[5] { "ID", "Level", "AssistIds", "Rewards", "NameStrKey" }, null, null, null)
		}));
	}
}
