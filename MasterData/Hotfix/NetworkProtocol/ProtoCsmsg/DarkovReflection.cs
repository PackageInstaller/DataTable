using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class DarkovReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovReflection();
}
