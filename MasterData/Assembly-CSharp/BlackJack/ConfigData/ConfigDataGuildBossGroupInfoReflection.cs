using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBossGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBossGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhR3VpbGRCb3NzR3JvdXBJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJLChxDb25maWdEYXRhR3VpbGRCb3NzR3JvdXBJbmZv\r\n            EgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEhAKCEJvc3NMaXN0GAQgAygF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBossGroupInfo), ConfigDataGuildBossGroupInfo.Parser, new string[3] { "ID", "Level", "BossList" }, null, null, null)
		}));
	}
}
