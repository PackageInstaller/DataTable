using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBufRandomGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBufRandomGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQnVmUmFuZG9tR3JvdXBJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJqChxDb25maWdEYXRhQnVmUmFuZG9tR3JvdXBJbmZv\r\n            EgoKAklEGAIgASgFEj4KEUJ1ZlJhbmRvbUl0ZW1MaXN0GAMgAygLMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQnVmUmFuZG9tSXRlbWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBufRandomGroupInfo), ConfigDataBufRandomGroupInfo.Parser, new string[2] { "ID", "BufRandomItemList" }, null, null, null)
		}));
	}
}
