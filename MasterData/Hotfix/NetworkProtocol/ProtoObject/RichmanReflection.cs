using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RichmanReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RichmanReflection();
}
