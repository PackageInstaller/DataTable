using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class CommonStatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern CommonStatReflection();
}
