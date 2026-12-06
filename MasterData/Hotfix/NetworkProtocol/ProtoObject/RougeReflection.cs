using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RougeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RougeReflection();
}
