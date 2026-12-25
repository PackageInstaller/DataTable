using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuUnrealSeaNodeClientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuUnrealSeaNodeClientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGFpV3VVbnJlYWxTZWFOb2RlQ2xpZW50SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ingEKJkNvbmZpZ0RhdGFUYWlXdVVu\r\n            cmVhbFNlYU5vZGVDbGllbnRJbmZvEgoKAklEGAIgASgFEg0KBU1hcElkGAMg\r\n            ASgFEhcKD1VucmVhbFNlYUluZm9JZBgEIAEoBRINCgVHcmlkWBgFIAEoBRIN\r\n            CgVHcmlkWRgGIAEoBRIQCghBY3RvcklkcxgHIAMoBRIQCghHcmlkbGlzdBgI\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuUnrealSeaNodeClientInfo), ConfigDataTaiWuUnrealSeaNodeClientInfo.Parser, new string[7] { "ID", "MapId", "UnrealSeaInfoId", "GridX", "GridY", "ActorIds", "Gridlist" }, null, null, null)
		}));
	}
}
