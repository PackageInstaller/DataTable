using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaDialogSectionInfoXYExReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaDialogSectionInfoXYExReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhVW5yZWFsU2VhRGlhbG9nU2VjdGlvbkluZm9YWUV4LnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJsCihDb25maWdEYXRhVW5yZWFs\r\n            U2VhRGlhbG9nU2VjdGlvbkluZm9YWUV4EgoKAklEGAIgASgFEgwKBFNob3cY\r\n            AyABKAUSEgoKTmFtZVN0cktleRgEIAEoCRISCgpEZXNjU3RyS2V5GAUgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaDialogSectionInfoXYEx), ConfigDataUnrealSeaDialogSectionInfoXYEx.Parser, new string[4] { "ID", "Show", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
