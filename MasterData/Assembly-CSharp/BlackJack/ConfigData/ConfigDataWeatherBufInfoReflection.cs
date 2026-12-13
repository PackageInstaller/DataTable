using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeatherBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeatherBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhV2VhdGhlckJ1ZkluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIsMBChhDb25maWdEYXRhV2VhdGhlckJ1ZkluZm8SCgoCSUQY\r\n            AiABKAUSEAoIUHJpb3JpdHkYAyABKAUSEgoKRWxhcHNlVHVybhgEIAEoBRIT\r\n            CgtDaGFyYWN0ZXJJRBgFIAEoBRIQCghCdWZmTGlzdBgGIAMoBRIzCgpMZXZl\r\n            bEluZm9zGAcgAygLMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTGV2ZWxJbmZv\r\n            EhkKEUJ1ZmZMaXN0V2hlbkxlYXZlGAggAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeatherBufInfo), ConfigDataWeatherBufInfo.Parser, new string[7] { "ID", "Priority", "ElapseTurn", "CharacterID", "BuffList", "LevelInfos", "BuffListWhenLeave" }, null, null, null)
		}));
	}
}
