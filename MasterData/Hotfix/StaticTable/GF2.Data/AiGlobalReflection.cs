using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class AiGlobalReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AiGlobalReflection();
}
