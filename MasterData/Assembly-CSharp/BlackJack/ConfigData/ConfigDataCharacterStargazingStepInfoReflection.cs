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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhQ2hhcmFjdGVyU3RhcmdhemluZ1N0ZXBJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKQAgolQ29uZmlnRGF0YUNoYXJhY3Rl\n            clN0YXJnYXppbmdTdGVwSW5mbxIKCgJJRBgCIAEoBRI6CghTdGVwVHlwZRgD\n            IAEoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLlN0YXJnYXppbmdTdGVwVHlw\n            ZRIQCghMZXZlbE51bRgEIAEoBRIWCg5DaGFyYWN0ZXJMZXZlbBgFIAEoBRIb\n            ChNOZWVkQ2hlY2tGb3JSZWN5Y2xlGAYgASgIEhIKCklzT25lR3JhZGUYByAB\n            KAgSDwoHQ29tbWVudBgIIAEoCRIRCglPcmllbnREZXMYCSABKAkSDAoESWNv\n            bhgKIAEoCRISCgpOYW1lU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStargazingStepInfo), ConfigDataCharacterStargazingStepInfo.Parser, new string[10] { "ID", "StepType", "LevelNum", "CharacterLevel", "NeedCheckForRecycle", "IsOneGrade", "Comment", "OrientDes", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
