using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DungeonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DungeonReflection();
}
