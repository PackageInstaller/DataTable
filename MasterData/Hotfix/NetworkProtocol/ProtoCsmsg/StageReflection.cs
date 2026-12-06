using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class StageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern StageReflection();
}
