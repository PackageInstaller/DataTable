using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class GeopoliticReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GeopoliticReflection();
}
