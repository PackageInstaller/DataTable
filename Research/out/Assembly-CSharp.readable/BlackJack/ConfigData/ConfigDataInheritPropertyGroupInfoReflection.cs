using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInheritPropertyGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInheritPropertyGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhSW5oZXJpdFByb3BlcnR5R3JvdXBJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJICiJDb25maWdEYXRhSW5oZXJpdFByb3Bl\r\n            cnR5R3JvdXBJbmZvEgoKAklEGAIgASgFEhYKDkluaGVyaXRQZXJjZW50GAMg\r\n            AygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInheritPropertyGroupInfo), ConfigDataInheritPropertyGroupInfo.Parser, new string[2] { "ID", "InheritPercent" }, null, null, null)
		}));
	}
}
