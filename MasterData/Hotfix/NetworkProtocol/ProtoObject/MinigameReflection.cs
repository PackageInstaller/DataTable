using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class MinigameReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern MinigameReflection();
}
