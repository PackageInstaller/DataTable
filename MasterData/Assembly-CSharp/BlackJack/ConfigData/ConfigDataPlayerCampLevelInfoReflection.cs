using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPlayerCampLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPlayerCampLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhUGxheWVyQ2FtcExldmVsSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iXAodQ29uZmlnRGF0YVBsYXllckNhbXBMZXZlbElu\n            Zm8SCgoCSUQYAiABKAUSCwoDRXhwGAMgASgFEg4KBlJld2FyZBgEIAEoBRIS\n            CgpOYW1lU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPlayerCampLevelInfo), ConfigDataPlayerCampLevelInfo.Parser, new string[4] { "ID", "Exp", "Reward", "NameStrKey" }, null, null, null)
		}));
	}
}
