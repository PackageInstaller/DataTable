using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaCityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaCityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQnVkZGhhQ2l0eUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIrwCChhDb25maWdEYXRhQnVkZGhhQ2l0eUluZm8SCgoCSUQY\r\n            AiABKAUSFAoMQ3V0SW5WaWRlb0lEGAMgASgFEi4KBFR5cGUYBCABKA4yIC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5CdWRkaGFUeXBlEhEKCUhhcmRTY29yZRgF\r\n            IAEoBRIWCg5CdWRkaGFUYXNrTGlzdBgGIAMoBRIPCgdTdG9yZUlEGAcgASgF\r\n            Eh4KFkJ1ZGRoYVN1cHBvcnRQb2ludEl0ZW0YCCABKAUSRAoSRXF1aXBTZXBh\r\n            cmF0b3JUeXBlGAkgASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBT\r\n            ZXBhcmF0b3JUeXBlEhgKEEFmZml4RWZmZWN0R3JvdXAYCiABKAUSEgoKUHJl\r\n            ZmFiUGF0aBgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaCityInfo), ConfigDataBuddhaCityInfo.Parser, new string[10] { "ID", "CutInVideoID", "Type", "HardScore", "BuddhaTaskList", "StoreID", "BuddhaSupportPointItem", "EquipSeparatorType", "AffixEffectGroup", "PrefabPath" }, null, null, null)
		}));
	}
}
