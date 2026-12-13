using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFlyObjetInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFlyObjetInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhRmx5T2JqZXRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKVAgoWQ29uZmlnRGF0YUZseU9iamV0SW5mbxIKCgJJRBgCIAEo\n            BRIZChFMYXVuY2hDb29yZGluYXRlWBgDIAEoAhIZChFMYXVuY2hDb29yZGlu\n            YXRlWRgEIAEoAhIZChFMYXVuY2hDb29yZGluYXRlWhgFIAEoAhI8Cg5UcmFq\n            ZWN0b3J5VHlwZRgGIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLlRyYWpl\n            Y3RvcnlUeXBlEhgKEFRyYWplY3RvcnlQYXJhbXMYByADKAUSGAoQRmx5T2Jq\n            ZXRWZWxvY2l0eRgIIAEoAhIWCg5GbHlPYmpldEVmZmVjdBgJIAEoBRIUCgxS\n            ZXBsYWNlRmx5SWQYCiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFlyObjetInfo), ConfigDataFlyObjetInfo.Parser, new string[9] { "ID", "LaunchCoordinateX", "LaunchCoordinateY", "LaunchCoordinateZ", "TrajectoryType", "TrajectoryParams", "FlyObjetVelocity", "FlyObjetEffect", "ReplaceFlyId" }, null, null, null)
		}));
	}
}
