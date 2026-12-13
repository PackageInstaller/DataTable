using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTeXuanFengLiGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTeXuanFengLiGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhVGVYdWFuRmVuZ0xpR3JvdXBJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJCCh9Db25maWdEYXRhVGVYdWFuRmVuZ0xpR3Jv\n            dXBJbmZvEgoKAklEGAIgASgFEhMKC0NhcmRQb29sSWRzGAMgAygFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTeXuanFengLiGroupInfo), ConfigDataTeXuanFengLiGroupInfo.Parser, new string[2] { "ID", "CardPoolIds" }, null, null, null)
		}));
	}
}
