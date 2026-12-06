using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class SocialReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern SocialReflection();
}
