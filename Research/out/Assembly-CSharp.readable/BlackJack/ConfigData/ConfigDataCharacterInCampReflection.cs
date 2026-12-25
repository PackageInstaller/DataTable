using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ2hhcmFjdGVySW5DYW1wLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byK2AQoZQ29uZmlnRGF0YUNoYXJhY3RlckluQ2FtcBIKCgJJ\r\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhMKC0NoYXJhY3RlcklEGAQg\r\n            ASgFEhQKDE9wZXJhdGlvbklEcxgFIAMoBRIbChNEZWZSYW5kb21EaWFsb2d1\r\n            ZUlEGAYgAygFEhYKDkludGVyYWN0QWN0aW9uGAcgAygFEhkKEURpYWxvZ3Vl\r\n            UXVpdFRpdGxlGAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterInCamp), ConfigDataCharacterInCamp.Parser, new string[7] { "ID", "VersionTag", "CharacterID", "OperationIDs", "DefRandomDialogueID", "InteractAction", "DialogueQuitTitle" }, null, null, null)
		}));
	}
}
