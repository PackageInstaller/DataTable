using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class TutorialReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern TutorialReflection();
}
