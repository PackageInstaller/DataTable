using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class SpBuffTypeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern SpBuffTypeReflection();
}
