using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class StorageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern StorageReflection();
}
