using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class CombatSettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern CombatSettingReflection();
}
