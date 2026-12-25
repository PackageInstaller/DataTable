using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterStargazingStepInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterStargazingStepInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQ2hhcmFjdGVyU3RhcmdhemluZ1N0ZXBJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKQAgolQ29uZmlnRGF0YUNoYXJhY3Rl\r\n            clN0YXJnYXppbmdTdGVwSW5mbxIKCgJJRBgCIAEoBRI6CghTdGVwVHlwZRgD\r\n            IAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLlN0YXJnYXppbmdTdGVwVHlw\r\n            ZRIQCghMZXZlbE51bRgEIAEoBRIWCg5DaGFyYWN0ZXJMZXZlbBgFIAEoBRIb\r\n            ChNOZWVkQ2hlY2tGb3JSZWN5Y2xlGAYgASgIEhIKCklzT25lR3JhZGUYByAB\r\n            KAgSDwoHQ29tbWVudBgIIAEoCRIRCglPcmllbnREZXMYCSABKAkSDAoESWNv\r\n            bhgKIAEoCRISCgpOYW1lU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStargazingStepInfo), ConfigDataCharacterStargazingStepInfo.Parser, new string[10] { "ID", "StepType", "LevelNum", "CharacterLevel", "NeedCheckForRecycle", "IsOneGrade", "Comment", "OrientDes", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
