using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaBattleSectionInfoXYExReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaBattleSectionInfoXYExReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhVW5yZWFsU2VhQmF0dGxlU2VjdGlvbkluZm9YWUV4LnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJYCihDb25maWdEYXRhVW5yZWFs\r\n            U2VhQmF0dGxlU2VjdGlvbkluZm9YWUV4EgoKAklEGAIgASgFEgwKBFNob3cY\r\n            AyABKAUSEgoKRGVzY1N0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaBattleSectionInfoXYEx), ConfigDataUnrealSeaBattleSectionInfoXYEx.Parser, new string[3] { "ID", "Show", "DescStrKey" }, null, null, null)
		}));
	}
}
