using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPropertiesInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPropertiesInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhUHJvcGVydGllc0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpUCChhDb25maWdEYXRhUHJvcGVydGllc0luZm8SCgoCSUQY\r\n            AiABKAUSDQoFR3JvdXAYAyABKAUSNgoJQWxnb3JpdGhtGAQgASgOMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuUHJvcGVydGllc0FMRxIQCghWaXNpYWJsZRgF\r\n            IAEoCBIUCgxTb3J0UHJpb3JpdHkYBiABKAUSFgoOU21hbGxJY29uSW1hZ2UY\r\n            ByABKAkSGAoQUHJvcGVydHlBY3RpdmF0ZRgIIAEoCBI4CghTaG93VHlwZRgJ\r\n            IAEoDjImLkJsYWNrSmFjay5Db25maWdEYXRhLlByb3BlcnR5U2hvd1R5cGUS\r\n            EgoKTmFtZVN0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPropertiesInfo), ConfigDataPropertiesInfo.Parser, new string[9] { "ID", "Group", "Algorithm", "Visiable", "SortPriority", "SmallIconImage", "PropertyActivate", "ShowType", "NameStrKey" }, null, null, null)
		}));
	}
}
