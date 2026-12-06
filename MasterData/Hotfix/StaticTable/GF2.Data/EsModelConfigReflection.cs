using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class EsModelConfigReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern EsModelConfigReflection();
}
