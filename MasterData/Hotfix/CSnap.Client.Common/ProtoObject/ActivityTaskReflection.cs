using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ActivityTaskReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityTaskReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpvYmplY3QvYWN0aXZpdHlfdGFzay5wcm90bxIMcHJvdG9fb2JqZWN0IkYK" + "DEFjdGl2aXR5VGFzaxIOCgZ0YXNrSWQYASABKAUSDQoFc3RhdGUYAiABKAUS" + "FwoPbGFzdFJlZnJlc2hUaW1lGAMgASgDIlkKDUFjdGl2aXR5VGFza3MSEgoK" + "YWN0aXZpdHlJZBgBIAEoBRI0ChBhY3Rpdml0eVRhc2tMaXN0GAIgAygLMhou" + "cHJvdG9fb2JqZWN0LkFjdGl2aXR5VGFzaypHChNBQ1RJVklUWV9UQVNLX1NU" + "QVRFEg0KCUFUU19Eb2luZxAAEhAKDEFUU19Db21wbGV0ZRABEg8KC0FUU19S" + "ZWNlaXZlEAIqQwoSQUNUSVZJVFlfVEFTS19UWVBFEgwKCEFUVF9Ob25lEAAS" + "CwoHQVRUX0RheRABEhIKDkFUVF9DdW11bGF0aXZlEAJCF1oVcHgvcHJvdG8v" + "cHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(ACTIVITY_TASK_STATE),
			typeof(ACTIVITY_TASK_TYPE)
		}, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ActivityTask), ActivityTask.Parser, new string[3] { "TaskId", "State", "LastRefreshTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ActivityTasks), ActivityTasks.Parser, new string[2] { "ActivityId", "ActivityTaskList" }, null, null, null)
		}));
	}
}
