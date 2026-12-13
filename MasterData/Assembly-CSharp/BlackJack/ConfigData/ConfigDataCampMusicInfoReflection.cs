using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampMusicInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampMusicInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2FtcE11c2ljSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i9AEKF0NvbmZpZ0RhdGFDYW1wTXVzaWNJbmZvEgoKAklEGAIg\r\n            ASgFEjwKD1VubG9ja0NvbmRpdGlvbhgDIAMoCzIjLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNvbmRpdGlvbkluZm8SMQoEVHlwZRgEIAEoDjIjLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNhbXBNdXNpY1R5cGUSFgoOTXVzaWNBc3NldFBhdGgY\r\n            BSABKAkSFQoNTXVzaWNJY29uUGF0aBgGIAEoCRISCgpOYW1lU3RyS2V5GAcg\r\n            ASgJEhkKEVVubG9ja0Vycm9yU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampMusicInfo), ConfigDataCampMusicInfo.Parser, new string[7] { "ID", "UnlockCondition", "Type", "MusicAssetPath", "MusicIconPath", "NameStrKey", "UnlockErrorStrKey" }, null, null, null)
		}));
	}
}
