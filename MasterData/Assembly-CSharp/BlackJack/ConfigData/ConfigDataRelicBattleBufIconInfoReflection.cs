using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRelicBattleBufIconInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRelicBattleBufIconInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhUmVsaWNCYXR0bGVCdWZJY29uSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iZAogQ29uZmlnRGF0YVJlbGljQmF0dGxlQnVm\n            SWNvbkluZm8SCgoCSUQYAiABKAUSDAoEUGF0aBgDIAEoCRISCgpEZXNjU3Ry\n            S2V5GAQgASgJEhIKCk5hbWVTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRelicBattleBufIconInfo), ConfigDataRelicBattleBufIconInfo.Parser, new string[4] { "ID", "Path", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
