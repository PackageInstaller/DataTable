using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiCollectGodDemonStoryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiCollectGodDemonStoryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhVGlhbkRpQ29sbGVjdEdvZERlbW9uU3RvcnlJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ7CihDb25maWdEYXRhVGlhbkRp\r\n            Q29sbGVjdEdvZERlbW9uU3RvcnlJbmZvEgoKAklEGAIgASgFEhMKC1NlY3Rp\r\n            b25JY29uGAMgASgJEhYKDlNlY3Rpb25OYW1lS2V5GAQgASgJEhYKDkNoYXB0\r\n            ZXJOYW1lS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiCollectGodDemonStoryInfo), ConfigDataTianDiCollectGodDemonStoryInfo.Parser, new string[4] { "ID", "SectionIcon", "SectionNameKey", "ChapterNameKey" }, null, null, null)
		}));
	}
}
