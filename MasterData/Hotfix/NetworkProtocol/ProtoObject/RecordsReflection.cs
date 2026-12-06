using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RecordsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RecordsReflection();
}
