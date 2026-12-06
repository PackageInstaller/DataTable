using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class PvpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PvpReflection();
}
