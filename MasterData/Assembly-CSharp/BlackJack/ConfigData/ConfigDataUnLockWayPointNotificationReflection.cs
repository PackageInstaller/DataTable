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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhVW5Mb2NrV2F5UG9pbnROb3RpZmljYXRpb24ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrYBCiRDb25maWdEYXRhVW5Mb2NrV2F5\n            UG9pbnROb3RpZmljYXRpb24SCgoCSUQYAiABKAUSPAoKVW5Mb2NrSW5mbxgD\n            IAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLlVuTG9ja1dheVBvaW50SWZu\n            bxJECgtNZXNzYWdlVHlwZRgEIAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlVuTG9ja1dheVBvaW50TWVzc2FnZVR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnLockWayPointNotification), ConfigDataUnLockWayPointNotification.Parser, new string[3] { "ID", "UnLockInfo", "MessageType" }, null, null, null)
		}));
	}
}
