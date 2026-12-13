using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleEventTriggerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleEventTriggerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQmF0dGxlRXZlbnRUcmlnZ2VySW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8itgIKIENvbmZpZ0RhdGFCYXR0bGVFdmVudFRy\n            aWdnZXJJbmZvEgoKAklEGAIgASgFEkEKC1RyaWdnZXJUeXBlGAMgASgOMiwu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlRXZlbnRUcmlnZ2VyVHlwZRIO\n            CgZQYXJhbTEYBCADKAUSDgoGUGFyYW0yGAUgAygFEjIKBlBhcmFtMxgGIAMo\n            CzIiLkJsYWNrSmFjay5Db25maWdEYXRhLkdyaWRQb3NpdGlvbhIOCgZQYXJh\n            bTQYByADKAUSHQoVU2NlbmVBY3Rpb25Hcm91cElkTHN0GAggAygFEh0KFVNj\n            ZW5lQWN0aW9uR3JvdXBXdExzdBgJIAMoBRIRCglDYW5SZXBlYXQYCiABKAgS\n            DgoGUGFyYW01GAsgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleEventTriggerInfo), ConfigDataBattleEventTriggerInfo.Parser, new string[10] { "ID", "TriggerType", "Param1", "Param2", "Param3", "Param4", "SceneActionGroupIdLst", "SceneActionGroupWtLst", "CanRepeat", "Param5" }, null, null, null)
		}));
	}
}
