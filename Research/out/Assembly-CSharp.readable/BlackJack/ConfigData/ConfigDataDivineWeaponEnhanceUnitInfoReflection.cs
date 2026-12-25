using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDivineWeaponEnhanceUnitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDivineWeaponEnhanceUnitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhRGl2aW5lV2VhcG9uRW5oYW5jZVVuaXRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKLAwolQ29uZmlnRGF0YURpdmluZVdl\r\n            YXBvbkVuaGFuY2VVbml0SW5mbxIKCgJJRBgCIAEoBRJDCghVbml0VHlwZRgD\r\n            IAEoDjIxLkJsYWNrSmFjay5Db25maWdEYXRhLkRpdmluZVdlYXBvbkVuaGFu\r\n            Y2VVbml0VHlwZRJRChBVbmxvY2tDb25kaXRpb25zGAQgAygLMjcuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuRGl2aW5lV2VhcG9uRW5oYW5jZVVuaXRVbmxvY2tD\r\n            b25kEjsKCFNsb3RUeXBlGAUgASgOMikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            U3RhckNyeXN0YWxTbG90VHlwZRINCgVJbmRleBgGIAEoBRIWCg5TbG90UmVj\r\n            b21tZW5kMRgHIAEoBRIWCg5TbG90UmVjb21tZW5kMhgIIAEoBRIWCg5TbG90\r\n            UmVjb21tZW5kMxgJIAEoBRIWCg5TbG90UmVjb21tZW5kNBgKIAEoBRISCgpO\r\n            YW1lU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDivineWeaponEnhanceUnitInfo), ConfigDataDivineWeaponEnhanceUnitInfo.Parser, new string[10] { "ID", "UnitType", "UnlockConditions", "SlotType", "Index", "SlotRecommend1", "SlotRecommend2", "SlotRecommend3", "SlotRecommend4", "NameStrKey" }, null, null, null)
		}));
	}
}
