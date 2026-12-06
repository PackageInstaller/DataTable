using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class SupportTeamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern SupportTeamReflection();
}
