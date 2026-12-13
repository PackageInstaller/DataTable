using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhSG9tZVRyYXZlbEV2ZW50SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ivwIKHUNvbmZpZ0RhdGFIb21lVHJhdmVsRXZlbnRJ\r\n            bmZvEgoKAklEGAIgASgFEkQKDUV2ZW50UG9vbFR5cGUYAyABKA4yLS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5Ib21lVHJhdmVsRXZlbnRQb29sVHlwZRI8CglF\r\n            dmVudFR5cGUYBCABKA4yKS5CbGFja0phY2suQ29uZmlnRGF0YS5Ib21lVHJh\r\n            dmVsRXZlbnRUeXBlEg8KB0dyb3VwSWQYBSABKAUSDgoGQ2l0eUlkGAYgASgF\r\n            EjcKCkNvbmRpdGlvbnMYByADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5D\r\n            b25kaXRpb25JbmZvEg4KBldlaWdodBgIIAEoBRIMCgREcnNjGAkgAygFEhYK\r\n            Dk5leHRQb29sRXZlbnRzGAogAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelEventInfo), ConfigDataHomeTravelEventInfo.Parser, new string[9] { "ID", "EventPoolType", "EventType", "GroupId", "CityId", "Conditions", "Weight", "Drsc", "NextPoolEvents" }, null, null, null)
		}));
	}
}
