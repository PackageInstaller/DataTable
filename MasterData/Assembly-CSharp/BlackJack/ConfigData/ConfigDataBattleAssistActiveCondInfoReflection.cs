using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleAssistActiveCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleAssistActiveCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQmF0dGxlQXNzaXN0QWN0aXZlQ29uZEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIuMBCiRDb25maWdEYXRhQmF0dGxlQXNz\r\n            aXN0QWN0aXZlQ29uZEluZm8SCgoCSUQYAiABKAUSSAoOQWN0aXZlQ29uZFR5\r\n            cGUYAyABKA4yMC5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVBc3Npc3RB\r\n            Y3RpdmVDb25kVHlwZRISCgpDb25kUGFyYW0xGAQgASgFEhIKCkNvbmRQYXJh\r\n            bTIYBSABKAUSEgoKQ29uZFBhcmFtMxgGIAEoBRIMCgRJY29uGAcgASgJEhsK\r\n            E0NvbmRpdGlvbkRlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleAssistActiveCondInfo), ConfigDataBattleAssistActiveCondInfo.Parser, new string[7] { "ID", "ActiveCondType", "CondParam1", "CondParam2", "CondParam3", "Icon", "ConditionDescStrKey" }, null, null, null)
		}));
	}
}
