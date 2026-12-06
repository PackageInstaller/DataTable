using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class PartsListReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PartsListReflection();
}
