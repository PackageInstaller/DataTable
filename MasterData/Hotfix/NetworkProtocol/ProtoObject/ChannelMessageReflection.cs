using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ChannelMessageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ChannelMessageReflection();
}
