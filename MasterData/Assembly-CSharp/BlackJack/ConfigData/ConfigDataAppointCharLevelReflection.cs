using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAppointCharLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAppointCharLevelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhQXBwb2ludENoYXJMZXZlbC5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8iVgoaQ29uZmlnRGF0YUFwcG9pbnRDaGFyTGV2ZWwSCgoC\n            SUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEhkKEURlc2NyaXB0aW9uU3Ry\n            S2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointCharLevel), ConfigDataAppointCharLevel.Parser, new string[3] { "ID", "LevelList", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
