using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class SystemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern SystemReflection();
}
