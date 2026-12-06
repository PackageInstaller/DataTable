using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class DromInteractReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DromInteractReflection();
}
