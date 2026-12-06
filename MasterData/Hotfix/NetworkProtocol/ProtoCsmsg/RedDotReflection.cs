using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class RedDotReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RedDotReflection();
}
