using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class MessageIdReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern MessageIdReflection();
}
