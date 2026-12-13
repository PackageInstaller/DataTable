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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQXBwb2ludENoYXJMZXZlbC5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iVgoaQ29uZmlnRGF0YUFwcG9pbnRDaGFyTGV2ZWwSCgoC\r\n            SUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEhkKEURlc2NyaXB0aW9uU3Ry\r\n            S2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointCharLevel), ConfigDataAppointCharLevel.Parser, new string[3] { "ID", "LevelList", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
