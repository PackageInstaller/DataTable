using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class KittycafeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern KittycafeReflection();
}
