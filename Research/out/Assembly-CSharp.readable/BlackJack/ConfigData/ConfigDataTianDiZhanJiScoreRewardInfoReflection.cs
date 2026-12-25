using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiScoreRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiScoreRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGlhbkRpWmhhbkppU2NvcmVSZXdhcmRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJjCiVDb25maWdEYXRhVGlhbkRpWmhh\r\n            bkppU2NvcmVSZXdhcmRJbmZvEgoKAklEGAIgASgFEg0KBVNjb3JlGAMgASgF\r\n            Eg4KBlJld2FyZBgEIAEoBRIPCgdFbnRyeUlkGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiScoreRewardInfo), ConfigDataTianDiZhanJiScoreRewardInfo.Parser, new string[4] { "ID", "Score", "Reward", "EntryId" }, null, null, null)
		}));
	}
}
