using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkovStageReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovStageReflection();
}
