using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaScoreRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaScoreRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQnVkZGhhU2NvcmVSZXdhcmRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJMCh9Db25maWdEYXRhQnVkZGhhU2NvcmVSZXdh\r\n            cmRJbmZvEgoKAklEGAIgASgFEg0KBVNjb3JlGAMgASgFEg4KBlJld2FyZBgE\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaScoreRewardInfo), ConfigDataBuddhaScoreRewardInfo.Parser, new string[3] { "ID", "Score", "Reward" }, null, null, null)
		}));
	}
}
