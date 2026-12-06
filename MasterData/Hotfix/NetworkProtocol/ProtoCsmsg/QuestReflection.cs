using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class QuestReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern QuestReflection();
}
