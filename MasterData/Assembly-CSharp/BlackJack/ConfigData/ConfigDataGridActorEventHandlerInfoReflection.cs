using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGridActorEventHandlerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGridActorEventHandlerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhR3JpZEFjdG9yRXZlbnRIYW5kbGVySW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8igwEKI0NvbmZpZ0RhdGFHcmlkQWN0b3JF\r\n            dmVudEhhbmRsZXJJbmZvEgoKAklEGAIgASgFEg8KB0V2ZW50SWQYAyABKAUS\r\n            PwoKQWN0aW9uTGlzdBgEIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLkJh\r\n            dHRsZUdyaWRBY3RvckFjdGlvbmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGridActorEventHandlerInfo), ConfigDataGridActorEventHandlerInfo.Parser, new string[3] { "ID", "EventId", "ActionList" }, null, null, null)
		}));
	}
}
