using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLimitModeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLimitModeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRmFCYW9MaW1pdE1vZGVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKRAQocQ29uZmlnRGF0YUZhQmFvTGltaXRNb2RlSW5m\r\n            bxIKCgJJRBgCIAEoBRJBCgxBY3Rpdml0eU1vZGUYAyABKA4yKy5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5GYUJhb0FjdGl2aXR5TW9kZVR5cGUSDgoGUGFyYW1z\r\n            GAQgAygFEhIKCk5hbWVTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLimitModeInfo), ConfigDataFaBaoLimitModeInfo.Parser, new string[4] { "ID", "ActivityMode", "Params", "NameStrKey" }, null, null, null)
		}));
	}
}
