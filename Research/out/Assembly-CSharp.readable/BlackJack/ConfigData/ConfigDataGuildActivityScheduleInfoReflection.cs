using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildActivityScheduleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildActivityScheduleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhR3VpbGRBY3Rpdml0eVNjaGVkdWxlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8izgEKI0NvbmZpZ0RhdGFHdWlsZEFjdGl2\r\n            aXR5U2NoZWR1bGVJbmZvEgoKAklEGAIgASgFEj0KDEFjdGl2aXR5VHlwZRgD\r\n            IAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRhLkd1aWxkQWN0aXZpdHlUeXBl\r\n            EhQKDFdlZWtTdGFydERheRgEIAEoBRIRCglTdGFydFRpbWUYBSABKAkSDgoG\r\n            RW5kRGF5GAYgASgFEg8KB0VuZFRpbWUYByABKAkSEgoKQWN0aXZpdHlJZBgI\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildActivityScheduleInfo), ConfigDataGuildActivityScheduleInfo.Parser, new string[7] { "ID", "ActivityType", "WeekStartDay", "StartTime", "EndDay", "EndTime", "ActivityId" }, null, null, null)
		}));
	}
}
