using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BdUnlockReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BdUnlockReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJkYi9iZF91bmxvY2sucHJvdG8SCHByb3RvX2RiIo0BChBVc2VyQmRVbmxv" + "Y2tJbmZvEkQKDmxldmVsX2JkX2dyb3VwGAMgAygLMiwucHJvdG9fZGIuVXNl" + "ckJkVW5sb2NrSW5mby5MZXZlbEJkR3JvdXBFbnRyeRozChFMZXZlbEJkR3Jv" + "dXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBQhNaEXB4" + "L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserBdUnlockInfo), UserBdUnlockInfo.Parser, new string[1] { "LevelBdGroup" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
