using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RpgMazeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RpgMazeReflection();
}
