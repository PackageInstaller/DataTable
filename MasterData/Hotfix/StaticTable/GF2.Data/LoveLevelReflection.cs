using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class LoveLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LoveLevelReflection();
}
