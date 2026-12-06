using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkovItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovItemReflection();
}
