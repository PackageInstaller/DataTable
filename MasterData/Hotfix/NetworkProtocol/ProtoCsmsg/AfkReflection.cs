using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class AfkReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AfkReflection();
}
