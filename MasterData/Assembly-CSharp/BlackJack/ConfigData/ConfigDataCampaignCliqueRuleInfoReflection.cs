using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampaignCliqueRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampaignCliqueRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQ2FtcGFpZ25DbGlxdWVSdWxlSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iSAogQ29uZmlnRGF0YUNhbXBhaWduQ2xpcXVl\n            UnVsZUluZm8SCgoCSUQYAiABKAUSGAoQRXhjbHVkZXRFdmVudElkcxgDIAMo\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampaignCliqueRuleInfo), ConfigDataCampaignCliqueRuleInfo.Parser, new string[2] { "ID", "ExcludetEventIds" }, null, null, null)
		}));
	}
}
