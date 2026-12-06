using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ChatReflection();
}
