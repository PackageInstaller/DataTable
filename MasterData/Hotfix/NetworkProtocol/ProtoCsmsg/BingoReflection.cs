using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class BingoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BingoReflection();
}
