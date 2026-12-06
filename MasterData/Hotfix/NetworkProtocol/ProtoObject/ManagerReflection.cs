using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ManagerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ManagerReflection();
}
