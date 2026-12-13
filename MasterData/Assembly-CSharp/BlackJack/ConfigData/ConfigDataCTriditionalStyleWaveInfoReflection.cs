using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleWaveInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleWaveInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVXYXZlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iaQojQ29uZmlnRGF0YUNUcmlkaXRpb25h\n            bFN0eWxlV2F2ZUluZm8SCgoCSUQYAiABKAUSFwoPRXh0cmFFeHBQZXJjZW50\n            GAMgASgFEh0KFUV4dHJhS2lsbFNjb3JlUGVyY2VudBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleWaveInfo), ConfigDataCTriditionalStyleWaveInfo.Parser, new string[3] { "ID", "ExtraExpPercent", "ExtraKillScorePercent" }, null, null, null)
		}));
	}
}
