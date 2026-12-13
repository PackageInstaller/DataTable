using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianBookDialogueInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianBookDialogueInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQmFvUWluZ1RpYW5Cb29rRGlhbG9ndWVJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKqAQolQ29uZmlnRGF0YUJhb1FpbmdU\r\n            aWFuQm9va0RpYWxvZ3VlSW5mbxIKCgJJRBgCIAEoBRI3CgpVbmxvY2tDb25k\r\n            GAMgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIS\r\n            CgpEaWFsb2d1ZUlkGAQgASgFEhQKDEN1dEluVmlkZW9JRBgFIAEoBRISCgpB\r\n            Y3Rpdml0eUlkGAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianBookDialogueInfo), ConfigDataBaoQingTianBookDialogueInfo.Parser, new string[5] { "ID", "UnlockCond", "DialogueId", "CutInVideoID", "ActivityId" }, null, null, null)
		}));
	}
}
