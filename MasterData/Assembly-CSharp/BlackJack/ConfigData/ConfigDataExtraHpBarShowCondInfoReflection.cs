using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExtraHpBarShowCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExtraHpBarShowCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhRXh0cmFIcEJhclNob3dDb25kSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8isAEKIENvbmZpZ0RhdGFFeHRyYUhwQmFyU2hv\n            d0NvbmRJbmZvEgoKAklEGAIgASgFEkQKDkFjdGl2ZUNvbmRUeXBlGAMgASgO\n            MiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXh0cmFIcEJhclNob3dDb25kVHlw\n            ZRISCgpDb25kUGFyYW0xGAQgASgFEhIKCkNvbmRQYXJhbTIYBSABKAUSEgoK\n            Q29uZFBhcmFtMxgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExtraHpBarShowCondInfo), ConfigDataExtraHpBarShowCondInfo.Parser, new string[5] { "ID", "ActiveCondType", "CondParam1", "CondParam2", "CondParam3" }, null, null, null)
		}));
	}
}
