using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ExDungeonsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ExDungeonsReflection();
}
