using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillAngerSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillAngerSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU2tpbGxBbmdlclNsb3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJ0ChxDb25maWdEYXRhU2tpbGxBbmdlclNsb3RJbmZv\r\n            EgoKAklEGAIgASgFEhUKDUFuZ2VyU2tpbGxJZHMYAyADKAUSGQoRQW5nZXJS\r\n            YWlzZUNvbmRJZHMYBCADKAUSFgoOQW5nZXJOZWNlc3NhcnkYBSABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillAngerSlotInfo), ConfigDataSkillAngerSlotInfo.Parser, new string[4] { "ID", "AngerSkillIds", "AngerRaiseCondIds", "AngerNecessary" }, null, null, null)
		}));
	}
}
