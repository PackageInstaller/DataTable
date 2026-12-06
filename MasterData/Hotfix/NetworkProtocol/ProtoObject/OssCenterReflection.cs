using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class OssCenterReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern OssCenterReflection();
}
