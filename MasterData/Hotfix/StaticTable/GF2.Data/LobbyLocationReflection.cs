using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class LobbyLocationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LobbyLocationReflection();
}
