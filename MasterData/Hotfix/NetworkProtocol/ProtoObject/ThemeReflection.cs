using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ThemeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ThemeReflection();
}
