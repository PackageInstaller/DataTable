using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class LobbyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LobbyReflection();
}
