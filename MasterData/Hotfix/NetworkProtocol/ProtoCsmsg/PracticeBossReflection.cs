using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class PracticeBossReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PracticeBossReflection();
}
