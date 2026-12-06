using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkZoneDbReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkZoneDbReflection();
}
