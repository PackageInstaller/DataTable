using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class ControlFightAutoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ControlFightAutoReflection();
}
