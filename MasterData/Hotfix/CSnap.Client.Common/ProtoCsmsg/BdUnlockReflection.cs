using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BdUnlockReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BdUnlockReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdtZXNzYWdlL2JkX3VubG9jay5wcm90bxILcHJvdG9fY3Ntc2caGW9iamVj" + "dC9iYXR0bGVfdG93ZXIucHJvdG8ilAEKElNDX1N5bmNBbGxCZFVubG9jaxJJ" + "Cg5sZXZlbF9iZF9ncm91cBgDIAMoCzIxLnByb3RvX2NzbXNnLlNDX1N5bmNB" + "bGxCZFVubG9jay5MZXZlbEJkR3JvdXBFbnRyeRozChFMZXZlbEJkR3JvdXBF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIpwBChZTQ19V" + "cGRhdGVCZFVubG9ja0xldmVsEk0KDmxldmVsX2JkX2dyb3VwGAMgAygLMjUu" + "cHJvdG9fY3Ntc2cuU0NfVXBkYXRlQmRVbmxvY2tMZXZlbC5MZXZlbEJkR3Jv" + "dXBFbnRyeRozChFMZXZlbEJkR3JvdXBFbnRyeRILCgNrZXkYASABKAUSDQoF" + "dmFsdWUYAiABKAU6AjgBQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90" + "bzM="), new FileDescriptor[1] { ProtoObject.BattleTowerReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(SC_SyncAllBdUnlock), SC_SyncAllBdUnlock.Parser, new string[1] { "LevelBdGroup" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_UpdateBdUnlockLevel), SC_UpdateBdUnlockLevel.Parser, new string[1] { "LevelBdGroup" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
