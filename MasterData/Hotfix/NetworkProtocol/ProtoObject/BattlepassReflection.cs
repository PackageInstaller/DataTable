using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattlepassReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BattlepassReflection();
}
