using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPreviewLevelGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPreviewLevelGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhUHJldmlld0xldmVsR3JvdXBJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJCCh9Db25maWdEYXRhUHJldmlld0xldmVsR3Jv\r\n            dXBJbmZvEgoKAklEGAIgASgFEhMKC0xldmVsSWRMaXN0GAMgAygFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPreviewLevelGroupInfo), ConfigDataPreviewLevelGroupInfo.Parser, new string[2] { "ID", "LevelIdList" }, null, null, null)
		}));
	}
}
