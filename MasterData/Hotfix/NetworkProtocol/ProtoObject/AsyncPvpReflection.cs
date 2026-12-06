using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class AsyncPvpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AsyncPvpReflection();
}
