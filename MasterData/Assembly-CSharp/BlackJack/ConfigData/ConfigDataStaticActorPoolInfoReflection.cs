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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhU3RhdGljQWN0b3JQb29sSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i0wEKHUNvbmZpZ0RhdGFTdGF0aWNBY3RvclBvb2xJ\n            bmZvEgoKAklEGAIgASgFEjsKCFBvb2xUeXBlGAMgASgOMikuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuU3RhdGljQWN0b3JQb29sVHlwZRIOCgZQYXJhbTEYBCAB\n            KAUSQwoKRmlsdGVyVHlwZRgFIAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlN0YXRpY0FjdG9yUG9vbEZpbHRlclR5cGUSFAoMRmlsdGVyUGFyYW1zGAYg\n            AygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStaticActorPoolInfo), ConfigDataStaticActorPoolInfo.Parser, new string[5] { "ID", "PoolType", "Param1", "FilterType", "FilterParams" }, null, null, null)
		}));
	}
}
