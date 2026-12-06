using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class AiChatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AiChatReflection();
}
