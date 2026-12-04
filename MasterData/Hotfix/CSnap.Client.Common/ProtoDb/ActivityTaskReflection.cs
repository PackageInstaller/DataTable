using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class ActivityTaskReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityTaskReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZkYi9hY3Rpdml0eV90YXNrLnByb3RvEghwcm90b19kYhoab2JqZWN0L2Fj" + "dGl2aXR5X3Rhc2sucHJvdG8iRgoQVXNlckFjdGl2aXR5VGFzaxIyCg1hY3Rp" + "dml0eVRhc2tzGAEgAygLMhsucHJvdG9fb2JqZWN0LkFjdGl2aXR5VGFza3NC" + "E1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.ActivityTaskReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserActivityTask), UserActivityTask.Parser, new string[1] { "ActivityTasks" }, null, null, null)
		}));
	}
}
