using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class AchievementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AchievementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRkYi9hY2hpZXZlbWVudC5wcm90bxIIcHJvdG9fZGIiKQoLQWNoaWV2ZW1l" + "bnQSCgoCaWQYASABKAUSDgoGc3RhdHVzGAIgASgFIj4KD0FjaGlldmVtZW50" + "TGlzdBIrCgxhY2hpZXZlbWVudHMYASADKAsyFS5wcm90b19kYi5BY2hpZXZl" + "bWVudEITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Achievement), Achievement.Parser, new string[2] { "Id", "Status" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AchievementList), AchievementList.Parser, new string[1] { "Achievements" }, null, null, null)
		}));
	}
}
