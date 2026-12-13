using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordDictionaryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordDictionaryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ3Jvc3N3b3JkRGljdGlvbmFyeUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlQKIUNvbmZpZ0RhdGFDcm9zc3dvcmREaWN0\r\n            aW9uYXJ5SW5mbxIKCgJJRBgCIAEoBRIMCgRTb3J0GAMgASgFEhUKDVdvcmRT\r\n            dHJTdHJLZXkYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordDictionaryInfo), ConfigDataCrosswordDictionaryInfo.Parser, new string[3] { "ID", "Sort", "WordStrStrKey" }, null, null, null)
		}));
	}
}
