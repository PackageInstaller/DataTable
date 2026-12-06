using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class LoungeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LoungeReflection();
}
