using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class GunReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GunReflection();
}
