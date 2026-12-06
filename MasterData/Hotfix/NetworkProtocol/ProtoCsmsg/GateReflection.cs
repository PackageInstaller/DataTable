using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class GateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GateReflection();
}
