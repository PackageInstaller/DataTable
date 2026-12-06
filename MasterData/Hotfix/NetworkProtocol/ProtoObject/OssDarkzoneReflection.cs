using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class OssDarkzoneReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern OssDarkzoneReflection();
}
