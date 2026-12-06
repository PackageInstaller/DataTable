using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DbReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DbReflection();
}
