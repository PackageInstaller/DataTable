using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class AssistantReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern AssistantReflection();
}
