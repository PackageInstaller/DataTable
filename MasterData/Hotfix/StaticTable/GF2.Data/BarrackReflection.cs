using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class BarrackReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BarrackReflection();
}
