using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class BattlepassReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BattlepassReflection();
}
