using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCharacterTagTextInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCharacterTagTextInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhSG9tZVRyYXZlbENoYXJhY3RlclRhZ1RleHRJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJbCihDb25maWdEYXRhSG9tZVRy\n            YXZlbENoYXJhY3RlclRhZ1RleHRJbmZvEgoKAklEGAIgASgFEhIKClZpc2li\n            aWxpdHkYAyABKAgSDwoHVGV4dExvYxgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCharacterTagTextInfo), ConfigDataHomeTravelCharacterTagTextInfo.Parser, new string[3] { "ID", "Visibility", "TextLoc" }, null, null, null)
		}));
	}
}
