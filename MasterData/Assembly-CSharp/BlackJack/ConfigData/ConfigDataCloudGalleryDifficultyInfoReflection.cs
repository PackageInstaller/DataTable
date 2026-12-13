using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCloudGalleryDifficultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCloudGalleryDifficultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQ2xvdWRHYWxsZXJ5RGlmZmljdWx0eUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIsgBCiRDb25maWdEYXRhQ2xvdWRHYWxs\r\n            ZXJ5RGlmZmljdWx0eUluZm8SCgoCSUQYAiABKAUSRAoKRGlmZmljdWx0eRgD\r\n            IAEoDjIwLkJsYWNrSmFjay5Db25maWdEYXRhLkNsb3VkR2FsbGVyeURpZmZp\r\n            Y3VsdHlUeXBlEg0KBUxldmVsGAQgASgFEhMKC0xldmVsSWRMaXN0GAUgAygF\r\n            EhIKCkJhc2ljU2NvcmUYBiABKAUSFgoOUmFuZG9tTGV2ZWxOdW0YByABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCloudGalleryDifficultyInfo), ConfigDataCloudGalleryDifficultyInfo.Parser, new string[6] { "ID", "Difficulty", "Level", "LevelIdList", "BasicScore", "RandomLevelNum" }, null, null, null)
		}));
	}
}
