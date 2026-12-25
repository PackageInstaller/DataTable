using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameJoinModeGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameJoinModeGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQm90R2FtZUpvaW5Nb2RlR3JvdXBJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJVCiJDb25maWdEYXRhQm90R2FtZUpvaW5N\r\n            b2RlR3JvdXBJbmZvEgoKAklEGAIgASgFEhIKCkpvaW5Nb2RlSWQYAyABKAUS\r\n            DwoHS2V5TGlzdBgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameJoinModeGroupInfo), ConfigDataBotGameJoinModeGroupInfo.Parser, new string[3] { "ID", "JoinModeId", "KeyList" }, null, null, null)
		}));
	}
}
