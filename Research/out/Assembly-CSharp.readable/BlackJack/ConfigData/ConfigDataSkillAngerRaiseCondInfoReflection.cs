using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillAngerRaiseCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillAngerRaiseCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2tpbGxBbmdlclJhaXNlQ29uZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpQBCiFDb25maWdEYXRhU2tpbGxBbmdlclJh\r\n            aXNlQ29uZEluZm8SCgoCSUQYAiABKAUSPwoIQ29uZFR5cGUYAyABKA4yLS5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5Ta2lsbEFuZ2VyUmFpc2VDb25kVHlwZRIO\r\n            CgZQYXJhbTEYBCABKAUSEgoKQW5nZXJQb2ludBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillAngerRaiseCondInfo), ConfigDataSkillAngerRaiseCondInfo.Parser, new string[4] { "ID", "CondType", "Param1", "AngerPoint" }, null, null, null)
		}));
	}
}
