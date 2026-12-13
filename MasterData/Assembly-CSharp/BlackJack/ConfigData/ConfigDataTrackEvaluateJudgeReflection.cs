using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTrackEvaluateJudgeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTrackEvaluateJudgeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhVHJhY2tFdmFsdWF0ZUp1ZGdlLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJ8ChxDb25maWdEYXRhVHJhY2tFdmFsdWF0ZUp1ZGdl\r\n            EgoKAklEGAIgASgFEj8KDEV2YWx1YXRlVHlwZRgDIAEoDjIpLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLk11c2ljYWxFdmFsdWF0ZVR5cGUSDwoHUGVyY2VudBgE\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTrackEvaluateJudge), ConfigDataTrackEvaluateJudge.Parser, new string[3] { "ID", "EvaluateType", "Percent" }, null, null, null)
		}));
	}
}
