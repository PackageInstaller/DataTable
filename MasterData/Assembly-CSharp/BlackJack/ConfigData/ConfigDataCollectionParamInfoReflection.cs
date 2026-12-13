using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCollectionParamInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCollectionParamInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQ29sbGVjdGlvblBhcmFtSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ivgEKHUNvbmZpZ0RhdGFDb2xsZWN0aW9uUGFyYW1J\n            bmZvEgoKAklEGAIgASgFEi8KB0Nob2ljZTEYAyADKAsyHi5CbGFja0phY2su\n            Q29uZmlnRGF0YS5JdGVtSW5mbxIvCgdDaG9pY2UyGAQgAygLMh4uQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SLwoHQ2hvaWNlMxgFIAMoCzIeLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionParamInfo), ConfigDataCollectionParamInfo.Parser, new string[4] { "ID", "Choice1", "Choice2", "Choice3" }, null, null, null)
		}));
	}
}
