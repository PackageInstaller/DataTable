using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouWayPointGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouWayPointGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhWGl5b3VXYXlQb2ludEdyb3VwSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8i3gEKIENvbmZpZ0RhdGFYaXlvdVdheVBvaW50\n            R3JvdXBJbmZvEgoKAklEGAIgASgFEjUKBFR5cGUYAyABKA4yJy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5YaXlvdVdheVBvaW50VHlwZRJFChZXYXlQb2ludFdl\n            aWdodEl0ZW1MaXN0GAQgAygLMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuWGl5\n            b3VXZWlnaHRJdGVtEhwKFFJld2FyZERyb3VwR3JvdXBMaXN0GAUgAygFEhIK\n            CkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouWayPointGroupInfo), ConfigDataXiyouWayPointGroupInfo.Parser, new string[5] { "ID", "Type", "WayPointWeightItemList", "RewardDroupGroupList", "DescStrKey" }, null, null, null)
		}));
	}
}
