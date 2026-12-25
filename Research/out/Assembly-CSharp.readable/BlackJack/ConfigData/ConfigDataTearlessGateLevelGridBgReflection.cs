using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateLevelGridBgReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateLevelGridBgReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhVGVhcmxlc3NHYXRlTGV2ZWxHcmlkQmcucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIjwKIUNvbmZpZ0RhdGFUZWFybGVzc0dhdGVM\r\n            ZXZlbEdyaWRCZxIKCgJJRBgCIAEoBRILCgNSZXMYAyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateLevelGridBg), ConfigDataTearlessGateLevelGridBg.Parser, new string[2] { "ID", "Res" }, null, null, null)
		}));
	}
}
