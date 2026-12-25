using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorBufActiveCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorBufActiveCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQWN0b3JCdWZBY3RpdmVDb25kSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i8gEKIENvbmZpZ0RhdGFBY3RvckJ1ZkFjdGl2\r\n            ZUNvbmRJbmZvEgoKAklEGAIgASgFEkQKDkFjdGl2ZUNvbmRUeXBlGAMgASgO\r\n            MiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JCdWZBY3RpdmVDb25kVHlw\r\n            ZRISCgpDb25kUGFyYW0xGAQgASgFEhIKCkNvbmRQYXJhbTIYBSABKAUSEgoK\r\n            Q29uZFBhcmFtMxgGIAEoBRISCgpDb25kUGFyYW00GAcgASgFEhIKCkNvbmRQ\r\n            YXJhbTUYCCABKAUSGAoQQ29uZGl0aW9uSW52ZXJzZRgJIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorBufActiveCondInfo), ConfigDataActorBufActiveCondInfo.Parser, new string[8] { "ID", "ActiveCondType", "CondParam1", "CondParam2", "CondParam3", "CondParam4", "CondParam5", "ConditionInverse" }, null, null, null)
		}));
	}
}
