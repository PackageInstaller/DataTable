using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkovTechReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovTechReflection();
}
