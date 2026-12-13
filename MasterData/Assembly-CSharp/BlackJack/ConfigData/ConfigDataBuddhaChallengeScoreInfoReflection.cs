using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaChallengeScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaChallengeScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQnVkZGhhQ2hhbGxlbmdlU2NvcmVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJOCiJDb25maWdEYXRhQnVkZGhhQ2hhbGxl\r\n            bmdlU2NvcmVJbmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgAygFEg0KBVNj\r\n            b3JlGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaChallengeScoreInfo), ConfigDataBuddhaChallengeScoreInfo.Parser, new string[3] { "ID", "Level", "Score" }, null, null, null)
		}));
	}
}
