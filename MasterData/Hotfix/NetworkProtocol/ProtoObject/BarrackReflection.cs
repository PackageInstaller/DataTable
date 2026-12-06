using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BarrackReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BarrackReflection();
}
