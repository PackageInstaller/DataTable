using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class ButtgameParamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern ButtgameParamReflection();
}
