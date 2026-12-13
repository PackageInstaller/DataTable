using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhRGl2aW5lV2VhcG9uSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8inAEKGkNvbmZpZ0RhdGFEaXZpbmVXZWFwb25JbmZvEgoK\r\n            AklEGAIgASgFEiAKGFVubG9ja1dlYXBvbkVuaGFuY2VMZXZlbBgDIAEoBRIU\r\n            CgxBY2hpZXZlbWVudHMYBCADKAUSFQoNRW5oYW5jZUdyb3VwcxgFIAMoBRIT\r\n            CgtTa2lsbFVuaXRJZBgGIAEoBRIOCgZJc0Zha2UYByABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponInfo), ConfigDataDivineWeaponInfo.Parser, new string[6] { "ID", "UnlockWeaponEnhanceLevel", "Achievements", "EnhanceGroups", "SkillUnitId", "IsFake" }, null, null, null)
		}));
	}
}
