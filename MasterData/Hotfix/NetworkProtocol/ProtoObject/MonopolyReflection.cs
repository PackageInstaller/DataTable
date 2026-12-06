using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class MonopolyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern MonopolyReflection();
}
