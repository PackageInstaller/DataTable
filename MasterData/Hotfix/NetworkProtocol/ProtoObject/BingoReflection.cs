using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BingoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BingoReflection();
}
