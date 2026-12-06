using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkovTrieReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovTrieReflection();
}
