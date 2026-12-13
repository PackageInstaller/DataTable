using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterTopLvFixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterTopLvFixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2hhcmFjdGVyVG9wTHZGaXhJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJJCh9Db25maWdEYXRhQ2hhcmFjdGVyVG9wTHZG\r\n            aXhJbmZvEgoKAklEGAIgASgFEhoKEkZpeFByb3BlcnR5R3JvdXBJZBgDIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterTopLvFixInfo), ConfigDataCharacterTopLvFixInfo.Parser, new string[2] { "ID", "FixPropertyGroupId" }, null, null, null)
		}));
	}
}
