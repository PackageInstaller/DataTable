using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateCollectionGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateCollectionGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlQ29sbGVjdGlvbkdyb3VwLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJbCiVDb25maWdEYXRhVGVhcmxlc3NH\n            YXRlQ29sbGVjdGlvbkdyb3VwEgoKAklEGAIgASgFEhIKClNlcmllc0xpc3QY\n            AyADKAUSEgoKTmFtZVN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCollectionGroup), ConfigDataTearlessGateCollectionGroup.Parser, new string[3] { "ID", "SeriesList", "NameStrKey" }, null, null, null)
		}));
	}
}
