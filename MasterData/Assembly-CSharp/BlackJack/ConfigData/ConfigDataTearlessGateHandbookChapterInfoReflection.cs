using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateHandbookChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateHandbookChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVGVhcmxlc3NHYXRlSGFuZGJvb2tDaGFwdGVySW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iggEKKUNvbmZpZ0RhdGFUZWFy\r\n            bGVzc0dhdGVIYW5kYm9va0NoYXB0ZXJJbmZvEgoKAklEGAIgASgFEjMKB1Jl\r\n            d2FyZHMYAyADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5LZXlWYWx1ZUlu\r\n            Zm8SFAoMSGFuZGJvb2tOYW1lGAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateHandbookChapterInfo), ConfigDataTearlessGateHandbookChapterInfo.Parser, new string[3] { "ID", "Rewards", "HandbookName" }, null, null, null)
		}));
	}
}
