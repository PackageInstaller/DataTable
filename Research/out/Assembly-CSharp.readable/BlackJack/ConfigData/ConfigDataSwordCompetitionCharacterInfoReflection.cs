using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSwordCompetitionCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSwordCompetitionCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhU3dvcmRDb21wZXRpdGlvbkNoYXJhY3RlckluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIqwBCidDb25maWdEYXRhU3dvcmRD\r\n            b21wZXRpdGlvbkNoYXJhY3RlckluZm8SCgoCSUQYAiABKAUSFgoOVW5sb2Nr\r\n            UG9pbnRJZHMYAyABKAUSEQoJSGVhZEltYWdlGAQgASgJEhkKEVN3b3JkQWNo\r\n            aWV2ZW1lbnRzGAUgAygFEhIKCk5hbWVTdHJLZXkYBiABKAkSGwoTQ2hhcmFj\r\n            dGVyVGV4dFN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSwordCompetitionCharacterInfo), ConfigDataSwordCompetitionCharacterInfo.Parser, new string[6] { "ID", "UnlockPointIds", "HeadImage", "SwordAchievements", "NameStrKey", "CharacterTextStrKey" }, null, null, null)
		}));
	}
}
