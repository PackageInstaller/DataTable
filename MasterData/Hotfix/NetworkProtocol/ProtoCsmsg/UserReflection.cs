using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class UserReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern UserReflection();
}
