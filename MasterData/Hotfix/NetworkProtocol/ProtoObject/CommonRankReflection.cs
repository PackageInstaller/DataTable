using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class CommonRankReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern CommonRankReflection();
}
