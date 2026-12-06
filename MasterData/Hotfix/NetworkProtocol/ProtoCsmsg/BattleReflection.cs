using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class BattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BattleReflection();
}
