using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildMissionGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildMissionGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhR3VpbGRNaXNzaW9uR3JvdXBJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJCCh9Db25maWdEYXRhR3VpbGRNaXNzaW9uR3Jv\r\n            dXBJbmZvEgoKAklEGAIgASgFEhMKC01pc3Npb25MaXN0GAMgAygFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildMissionGroupInfo), ConfigDataGuildMissionGroupInfo.Parser, new string[2] { "ID", "MissionList" }, null, null, null)
		}));
	}
}
