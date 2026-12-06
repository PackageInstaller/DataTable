using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class AchievementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AchievementReflection();
}
