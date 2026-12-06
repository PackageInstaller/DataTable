using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkZoneSystemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkZoneSystemReflection();
}
