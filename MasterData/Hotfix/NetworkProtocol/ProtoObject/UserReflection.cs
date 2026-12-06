using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class UserReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern UserReflection();
}
