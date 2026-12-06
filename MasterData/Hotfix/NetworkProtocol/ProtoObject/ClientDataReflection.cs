using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ClientDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ClientDataReflection();
}
