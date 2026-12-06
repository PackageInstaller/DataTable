using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class DungeonEntryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DungeonEntryReflection();
}
