using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class ModelConfigReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ModelConfigReflection();
}
