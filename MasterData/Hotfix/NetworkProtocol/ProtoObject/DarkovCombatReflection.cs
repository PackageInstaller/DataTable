using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DarkovCombatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern DarkovCombatReflection();
}
