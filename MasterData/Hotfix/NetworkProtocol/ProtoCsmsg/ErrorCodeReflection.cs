using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class ErrorCodeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ErrorCodeReflection();
}
