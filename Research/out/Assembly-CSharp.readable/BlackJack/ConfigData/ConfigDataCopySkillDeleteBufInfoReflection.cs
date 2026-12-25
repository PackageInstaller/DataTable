using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCopySkillDeleteBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCopySkillDeleteBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ29weVNraWxsRGVsZXRlQnVmSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iZQogQ29uZmlnRGF0YUNvcHlTa2lsbERlbGV0\r\n            ZUJ1ZkluZm8SCgoCSUQYAiABKAUSNQoKQ2F0ZWdvcmllcxgDIAMoDjIhLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkJ1ZkNhdGVnb3J5YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCopySkillDeleteBufInfo), ConfigDataCopySkillDeleteBufInfo.Parser, new string[2] { "ID", "Categories" }, null, null, null)
		}));
	}
}
