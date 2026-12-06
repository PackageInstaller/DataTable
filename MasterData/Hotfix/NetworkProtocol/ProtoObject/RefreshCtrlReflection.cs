using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RefreshCtrlReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern RefreshCtrlReflection();
}
