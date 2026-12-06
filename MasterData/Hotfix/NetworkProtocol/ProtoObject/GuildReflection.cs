using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class GuildReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern GuildReflection();
}
