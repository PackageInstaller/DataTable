using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class PvpHighReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PvpHighReflection();
}
