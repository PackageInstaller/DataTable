using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class GlobalLineupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GlobalLineupReflection();
}
