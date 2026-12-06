using Google.Protobuf.Reflection;

namespace GF2.Data;

public static class PackageRecommendReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static extern PackageRecommendReflection();
}
