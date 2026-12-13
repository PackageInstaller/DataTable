using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameJoinModeResInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameJoinModeResInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQm90R2FtZUpvaW5Nb2RlUmVzSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8ifAogQ29uZmlnRGF0YUJvdEdhbWVKb2luTW9k\n            ZVJlc0luZm8SCgoCSUQYAiABKAUSFAoMRnJhbWVSZXNQYXRoGAMgASgJEhQK\n            DEltYWdlUmVzUGF0aBgEIAEoCRIMCgRUeXBlGAUgASgFEhIKCk5hbWVTdHJL\n            ZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameJoinModeResInfo), ConfigDataBotGameJoinModeResInfo.Parser, new string[5] { "ID", "FrameResPath", "ImageResPath", "Type", "NameStrKey" }, null, null, null)
		}));
	}
}
