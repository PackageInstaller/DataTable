using System;
using Google.Protobuf.Reflection;

namespace BProto.V.Task;

public static class TaskReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TaskReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Chdwcm90by9zeXN0ZW0vVGFzay5wcm90bxIMbXNnX3Yuc3lzdGVtIjUKCFRh" + "c2tDb25kEgwKBHR5cGUYASABKAUSDAoEbWFyaxgCIAEoBRINCgV2YWx1ZRgD" + "IAEoAyJWCghUYXNrSW5mbxIPCgd0YXNrX2lkGAEgASgDEg4KBnN0YXR1cxgC" + "IAEoBRIpCgljb25kX2xpc3QYAyADKAsyFi5tc2dfdi5zeXN0ZW0uVGFza0Nv" + "bmQiNAoMVGFza0luZm9MaXN0EiQKBGxpc3QYASADKAsyFi5tc2dfdi5zeXN0" + "ZW0uVGFza0luZm9CEKoCDUJQcm90by5WLlRhc2tiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(TaskCond), TaskCond.Parser, new string[3] { "Type", "Mark", "Value" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TaskInfo), TaskInfo.Parser, new string[3] { "TaskId", "Status", "CondList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TaskInfoList), TaskInfoList.Parser, new string[1] { "List" }, null, null, null)
		}));
	}
}
