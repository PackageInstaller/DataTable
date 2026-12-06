using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class SensitiveWordInjectionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern SensitiveWordInjectionReflection();
}
