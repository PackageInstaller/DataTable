using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStarUpExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStarUpExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhU3RhclVwRXh0SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iigEKF0NvbmZpZ0RhdGFTdGFyVXBFeHRJbmZvEgoKAklEGAIg\r\n            ASgFEg4KBkNoYXJJZBgDIAEoBRIMCgRTdGFyGAQgASgFEiwKBlJhcml0eRgF\r\n            IAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIXCg9DaGFyYWN0\r\n            ZXJTaG93SWQYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStarUpExtInfo), ConfigDataStarUpExtInfo.Parser, new string[5] { "ID", "CharId", "Star", "Rarity", "CharacterShowId" }, null, null, null)
		}));
	}
}
