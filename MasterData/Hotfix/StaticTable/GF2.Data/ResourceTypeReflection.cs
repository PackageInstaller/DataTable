using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class ResourceTypeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ResourceTypeReflection();
}
