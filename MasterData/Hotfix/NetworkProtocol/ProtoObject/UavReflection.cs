using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class UavReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern UavReflection();
}
