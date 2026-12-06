using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BaseReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BaseReflection();
}
