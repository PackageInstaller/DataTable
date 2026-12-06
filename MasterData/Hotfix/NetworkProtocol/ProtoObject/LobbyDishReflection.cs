using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class LobbyDishReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LobbyDishReflection();
}
