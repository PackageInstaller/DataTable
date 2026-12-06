using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class ChessPlayerLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ChessPlayerLevelReflection();
}
