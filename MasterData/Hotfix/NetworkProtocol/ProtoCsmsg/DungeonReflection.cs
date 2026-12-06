using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class DungeonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DungeonReflection();
}
