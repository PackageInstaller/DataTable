using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPreviewLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPreviewLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhUHJldmlld0xldmVsSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iaQoaQ29uZmlnRGF0YVByZXZpZXdMZXZlbEluZm8SCgoC\r\n            SUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJZBgDIAEoBRITCgtGaXJzdERyb3BJ\r\n            ZBgEIAEoBRITCgtDaGFyYWN0ZXJJZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPreviewLevelInfo), ConfigDataPreviewLevelInfo.Parser, new string[4] { "ID", "BattleSceneId", "FirstDropId", "CharacterId" }, null, null, null)
		}));
	}
}
