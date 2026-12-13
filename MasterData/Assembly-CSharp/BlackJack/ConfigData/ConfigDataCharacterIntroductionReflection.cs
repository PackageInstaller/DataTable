using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterIntroductionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterIntroductionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2hhcmFjdGVySW50cm9kdWN0aW9uLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJoCh9Db25maWdEYXRhQ2hhcmFjdGVySW50cm9k\r\n            dWN0aW9uEgoKAklEGAIgASgFEg4KBkNoYXJJZBgDIAEoBRISCgpWZXJzaW9u\r\n            VGFnGAQgASgFEhUKDUNvbnRlbnRTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterIntroduction), ConfigDataCharacterIntroduction.Parser, new string[4] { "ID", "CharId", "VersionTag", "ContentStrKey" }, null, null, null)
		}));
	}
}
