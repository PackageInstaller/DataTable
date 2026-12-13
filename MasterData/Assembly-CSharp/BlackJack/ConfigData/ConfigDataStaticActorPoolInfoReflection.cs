using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStaticActorPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStaticActorPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU3RhdGljQWN0b3JQb29sSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i0wEKHUNvbmZpZ0RhdGFTdGF0aWNBY3RvclBvb2xJ\r\n            bmZvEgoKAklEGAIgASgFEjsKCFBvb2xUeXBlGAMgASgOMikuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuU3RhdGljQWN0b3JQb29sVHlwZRIOCgZQYXJhbTEYBCAB\r\n            KAUSQwoKRmlsdGVyVHlwZRgFIAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlN0YXRpY0FjdG9yUG9vbEZpbHRlclR5cGUSFAoMRmlsdGVyUGFyYW1zGAYg\r\n            AygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStaticActorPoolInfo), ConfigDataStaticActorPoolInfo.Parser, new string[5] { "ID", "PoolType", "Param1", "FilterType", "FilterParams" }, null, null, null)
		}));
	}
}
