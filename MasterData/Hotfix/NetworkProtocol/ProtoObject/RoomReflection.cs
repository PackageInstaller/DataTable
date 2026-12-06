using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RoomReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RoomReflection();
}
