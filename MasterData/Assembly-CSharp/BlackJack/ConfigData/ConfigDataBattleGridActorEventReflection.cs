using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleGridActorEventReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleGridActorEventReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQmF0dGxlR3JpZEFjdG9yRXZlbnQucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIn8KHkNvbmZpZ0RhdGFCYXR0bGVHcmlkQWN0b3JF\r\n            dmVudBIKCgJJRBgCIAEoBRJBCglFdmVudFR5cGUYAyABKA4yLi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5CYXR0bGVHcmlkQWN0b3JFdmVudFR5cGUSDgoGUGFy\r\n            YW0xGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleGridActorEvent), ConfigDataBattleGridActorEvent.Parser, new string[3] { "ID", "EventType", "Param1" }, null, null, null)
		}));
	}
}
