using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class StoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern StoreReflection();
}
