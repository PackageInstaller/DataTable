using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianQuestionClueInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianQuestionClueInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQmFvUWluZ1RpYW5RdWVzdGlvbkNsdWVJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ8CiVDb25maWdEYXRhQmFvUWluZ1Rp\r\n            YW5RdWVzdGlvbkNsdWVJbmZvEgoKAklEGAIgASgFEjcKClVubG9ja0NvbmQY\r\n            AyADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEg4K\r\n            BkNhc2VJZBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianQuestionClueInfo), ConfigDataBaoQingTianQuestionClueInfo.Parser, new string[3] { "ID", "UnlockCond", "CaseId" }, null, null, null)
		}));
	}
}
