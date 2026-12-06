using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ChatRoomReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ChatRoomReflection();
}
