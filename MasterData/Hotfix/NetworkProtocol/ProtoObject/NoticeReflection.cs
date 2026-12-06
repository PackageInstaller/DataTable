using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class NoticeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern NoticeReflection();
}
