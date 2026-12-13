using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillSoundInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillSoundInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhU2tpbGxTb3VuZEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvItwBChhDb25maWdEYXRhU2tpbGxTb3VuZEluZm8SCgoCSUQY\r\n            AiABKAUSNgoMQXR0YWNrV2VhcG9uGAMgAygOMiAuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuV2VhcG9uVHlwZRI6CgtBdHRhY2tBbmdsZRgEIAMoDjIlLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkF0dGFja0FuZ2xlVHlwZRJACg5BdHRhY2tTdHJl\r\n            bmd0aBgFIAMoDjIoLkJsYWNrSmFjay5Db25maWdEYXRhLkF0dGFja1N0cmVu\r\n            Z3RoVHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillSoundInfo), ConfigDataSkillSoundInfo.Parser, new string[4] { "ID", "AttackWeapon", "AttackAngle", "AttackStrength" }, null, null, null)
		}));
	}
}
