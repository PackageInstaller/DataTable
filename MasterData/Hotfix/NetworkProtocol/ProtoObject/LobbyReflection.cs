using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class LobbyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LobbyReflection();
}
