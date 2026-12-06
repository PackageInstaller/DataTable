using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class LanguageShieldReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern LanguageShieldReflection();
}
