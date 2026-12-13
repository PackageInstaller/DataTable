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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhQmFvUWluZ1RpYW5RdWVzdGlvbkNsdWVJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ8CiVDb25maWdEYXRhQmFvUWluZ1Rp\n            YW5RdWVzdGlvbkNsdWVJbmZvEgoKAklEGAIgASgFEjcKClVubG9ja0NvbmQY\n            AyADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEg4K\n            BkNhc2VJZBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianQuestionClueInfo), ConfigDataBaoQingTianQuestionClueInfo.Parser, new string[3] { "ID", "UnlockCond", "CaseId" }, null, null, null)
		}));
	}
}
