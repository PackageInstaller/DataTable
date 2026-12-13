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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhUHJldmlld0xldmVsSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8iaQoaQ29uZmlnRGF0YVByZXZpZXdMZXZlbEluZm8SCgoC\n            SUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJZBgDIAEoBRITCgtGaXJzdERyb3BJ\n            ZBgEIAEoBRITCgtDaGFyYWN0ZXJJZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPreviewLevelInfo), ConfigDataPreviewLevelInfo.Parser, new string[4] { "ID", "BattleSceneId", "FirstDropId", "CharacterId" }, null, null, null)
		}));
	}
}
