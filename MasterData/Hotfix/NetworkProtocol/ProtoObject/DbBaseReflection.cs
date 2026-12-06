using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DbBaseReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DbBaseReflection();
}
