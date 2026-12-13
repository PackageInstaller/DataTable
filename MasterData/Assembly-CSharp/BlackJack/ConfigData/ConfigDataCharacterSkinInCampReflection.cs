using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterSkinInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterSkinInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQ2hhcmFjdGVyU2tpbkluQ2FtcC5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8icgodQ29uZmlnRGF0YUNoYXJhY3RlclNraW5JbkNh\n            bXASCgoCSUQYAiABKAUSGgoSUmVwbGFjZUNoYXJhY3RlcklEGAMgASgFEhcK\n            D1NraW5DaGFyYWN0ZXJJRBgEIAEoBRIQCghQcmlvcml0eRgFIAEoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterSkinInCamp), ConfigDataCharacterSkinInCamp.Parser, new string[4] { "ID", "ReplaceCharacterID", "SkinCharacterID", "Priority" }, null, null, null)
		}));
	}
}
