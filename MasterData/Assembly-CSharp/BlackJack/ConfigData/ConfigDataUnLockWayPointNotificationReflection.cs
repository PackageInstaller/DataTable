using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnLockWayPointNotificationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnLockWayPointNotificationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVW5Mb2NrV2F5UG9pbnROb3RpZmljYXRpb24ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrYBCiRDb25maWdEYXRhVW5Mb2NrV2F5\r\n            UG9pbnROb3RpZmljYXRpb24SCgoCSUQYAiABKAUSPAoKVW5Mb2NrSW5mbxgD\r\n            IAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLlVuTG9ja1dheVBvaW50SWZu\r\n            bxJECgtNZXNzYWdlVHlwZRgEIAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlVuTG9ja1dheVBvaW50TWVzc2FnZVR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnLockWayPointNotification), ConfigDataUnLockWayPointNotification.Parser, new string[3] { "ID", "UnLockInfo", "MessageType" }, null, null, null)
		}));
	}
}
