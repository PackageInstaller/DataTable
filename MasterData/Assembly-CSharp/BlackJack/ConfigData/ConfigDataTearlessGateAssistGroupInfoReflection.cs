using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateAssistGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateAssistGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlQXNzaXN0R3JvdXBJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJECiVDb25maWdEYXRhVGVhcmxlc3NH\r\n            YXRlQXNzaXN0R3JvdXBJbmZvEgoKAklEGAIgASgFEg8KB0Fzc2lzdHMYAyAD\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateAssistGroupInfo), ConfigDataTearlessGateAssistGroupInfo.Parser, new string[2] { "ID", "Assists" }, null, null, null)
		}));
	}
}
