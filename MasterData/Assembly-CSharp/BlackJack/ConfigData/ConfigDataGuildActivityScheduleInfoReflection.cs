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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhR3VpbGRBY3Rpdml0eVNjaGVkdWxlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8izgEKI0NvbmZpZ0RhdGFHdWlsZEFjdGl2\n            aXR5U2NoZWR1bGVJbmZvEgoKAklEGAIgASgFEj0KDEFjdGl2aXR5VHlwZRgD\n            IAEoDjInLkJsYWNrSmFjay5Db25maWdEYXRhLkd1aWxkQWN0aXZpdHlUeXBl\n            EhQKDFdlZWtTdGFydERheRgEIAEoBRIRCglTdGFydFRpbWUYBSABKAkSDgoG\n            RW5kRGF5GAYgASgFEg8KB0VuZFRpbWUYByABKAkSEgoKQWN0aXZpdHlJZBgI\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildActivityScheduleInfo), ConfigDataGuildActivityScheduleInfo.Parser, new string[7] { "ID", "ActivityType", "WeekStartDay", "StartTime", "EndDay", "EndTime", "ActivityId" }, null, null, null)
		}));
	}
}
