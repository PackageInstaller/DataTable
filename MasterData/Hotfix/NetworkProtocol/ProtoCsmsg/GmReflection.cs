using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class GmReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GmReflection();
}
