using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterLocationDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterLocationDataReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQ2hhcmFjdGVyTG9jYXRpb25EYXRhLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJPCh9Db25maWdEYXRhQ2hhcmFjdGVyTG9jYXRp\n            b25EYXRhEgoKAklEGAIgASgFEgwKBFR5cGUYAyABKAUSEgoKTmFtZVN0cktl\n            eRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterLocationData), ConfigDataCharacterLocationData.Parser, new string[3] { "ID", "Type", "NameStrKey" }, null, null, null)
		}));
	}
}
