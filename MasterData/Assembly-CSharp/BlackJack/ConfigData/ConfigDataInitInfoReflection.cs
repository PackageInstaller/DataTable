using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhSW5pdEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIu8BChJDb25maWdEYXRhSW5pdEluZm8SCgoCSUQYAiABKAUSFAoMQ2hh\r\n            cmFjdGVySWRzGAMgAygFEgwKBEdvbGQYBCABKAUSDwoHQ3J5c3RhbBgFIAEo\r\n            BRISCgpTdGFydFdvcmxkGAYgASgFEhwKFFN0YXJ0V2F5UG9pbnRFdmVudElk\r\n            GAcgASgFEiIKGlN0YXJ0WGlKaWFuV2F5UG9pbnRFdmVudElkGAggASgFEi0K\r\n            BUl0ZW1zGAkgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\r\n            EwoLQXJlbmFUaWNrZXQYCiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInitInfo), ConfigDataInitInfo.Parser, new string[9] { "ID", "CharacterIds", "Gold", "Crystal", "StartWorld", "StartWayPointEventId", "StartXiJianWayPointEventId", "Items", "ArenaTicket" }, null, null, null)
		}));
	}
}
