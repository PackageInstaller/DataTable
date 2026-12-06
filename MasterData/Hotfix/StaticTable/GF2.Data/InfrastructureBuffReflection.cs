using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class InfrastructureBuffReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern InfrastructureBuffReflection();
}
