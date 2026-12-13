using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillAnnounceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillAnnounceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhU2tpbGxBbm5vdW5jZS5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ihgEKF0NvbmZpZ0RhdGFTa2lsbEFubm91bmNlEgoKAklEGAIg\n            ASgFEhYKDklzRW5hYmxlQ2FtZXJhGAMgASgIEhIKCk1vdGlvbk5hbWUYBCAB\n            KAkSEAoIRWZmZWN0SWQYBSABKAUSEgoKSXNFbmFibGVVSRgGIAEoCBINCgVT\n            b3VuZBgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillAnnounce), ConfigDataSkillAnnounce.Parser, new string[6] { "ID", "IsEnableCamera", "MotionName", "EffectId", "IsEnableUI", "Sound" }, null, null, null)
		}));
	}
}
