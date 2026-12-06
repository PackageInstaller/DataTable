using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattlepassCommonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern BattlepassCommonReflection();
}
