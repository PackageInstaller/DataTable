using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleCharacterPopupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleCharacterPopupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQmF0dGxlQ2hhcmFjdGVyUG9wdXBJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKEAQoiQ29uZmlnRGF0YUJhdHRsZUNoYXJh\r\n            Y3RlclBvcHVwSW5mbxIKCgJJRBgCIAEoBRITCgtDaGFyYWN0ZXJJZBgDIAEo\r\n            BRITCgtEZXNjMVN0cktleRgEIAEoCRITCgtEZXNjMlN0cktleRgFIAEoCRIT\r\n            CgtEZXNjM1N0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleCharacterPopupInfo), ConfigDataBattleCharacterPopupInfo.Parser, new string[5] { "ID", "CharacterId", "Desc1StrKey", "Desc2StrKey", "Desc3StrKey" }, null, null, null)
		}));
	}
}
