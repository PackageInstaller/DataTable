using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RobotChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RobotChatReflection();
}
