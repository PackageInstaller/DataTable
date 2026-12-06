using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class FriendReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern FriendReflection();
}
