using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class DarkZoneReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkZoneReflection();
}
