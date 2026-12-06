using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class PvpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PvpReflection();
}
