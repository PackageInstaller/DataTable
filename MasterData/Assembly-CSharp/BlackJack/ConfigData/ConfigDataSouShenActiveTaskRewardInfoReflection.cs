using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenActiveTaskRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenActiveTaskRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU291U2hlbkFjdGl2ZVRhc2tSZXdhcmRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ/CiVDb25maWdEYXRhU291U2hlbkFj\r\n            dGl2ZVRhc2tSZXdhcmRJbmZvEgoKAklEGAIgASgFEhEKCUFjdGl2ZU51bRgD\r\n            IAEoBRI3CgdSZXdhcmRzGAQgAygLMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            QWN0aXZlUmV3YXJkSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenActiveTaskRewardInfo), ConfigDataSouShenActiveTaskRewardInfo.Parser, new string[3] { "ID", "ActiveNum", "Rewards" }, null, null, null)
		}));
	}
}
