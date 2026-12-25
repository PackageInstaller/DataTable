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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhRmx5T2JqZXRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKVAgoWQ29uZmlnRGF0YUZseU9iamV0SW5mbxIKCgJJRBgCIAEo\r\n            BRIZChFMYXVuY2hDb29yZGluYXRlWBgDIAEoAhIZChFMYXVuY2hDb29yZGlu\r\n            YXRlWRgEIAEoAhIZChFMYXVuY2hDb29yZGluYXRlWhgFIAEoAhI8Cg5UcmFq\r\n            ZWN0b3J5VHlwZRgGIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLlRyYWpl\r\n            Y3RvcnlUeXBlEhgKEFRyYWplY3RvcnlQYXJhbXMYByADKAUSGAoQRmx5T2Jq\r\n            ZXRWZWxvY2l0eRgIIAEoAhIWCg5GbHlPYmpldEVmZmVjdBgJIAEoBRIUCgxS\r\n            ZXBsYWNlRmx5SWQYCiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFlyObjetInfo), ConfigDataFlyObjetInfo.Parser, new string[9] { "ID", "LaunchCoordinateX", "LaunchCoordinateY", "LaunchCoordinateZ", "TrajectoryType", "TrajectoryParams", "FlyObjetVelocity", "FlyObjetEffect", "ReplaceFlyId" }, null, null, null)
		}));
	}
}
