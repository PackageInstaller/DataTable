using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class ActivityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ActivityReflection();
}
