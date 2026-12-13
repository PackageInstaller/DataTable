using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillSwapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillSwapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhU2tpbGxTd2FwSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8itQEKF0NvbmZpZ0RhdGFTa2lsbFN3YXBJbmZvEgoKAklEGAIg\n            ASgFEhEKCVN3YXBTa2lsbBgDIAEoBRITCgtTd2FwQ29uZElkcxgEIAMoBRIW\n            Cg5Jc1Nob3dBbm5vdW5jZRgFIAEoCBIWCg5Ta2lsbFNpZ25JbmRleBgGIAEo\n            BRIZChFJc0luaGVyaXRDb29sRG93bhgHIAEoBRIbChNOZWVkU3VjY2Vzc2l2\n            ZUNoZWNrGAggASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillSwapInfo), ConfigDataSkillSwapInfo.Parser, new string[7] { "ID", "SwapSkill", "SwapCondIds", "IsShowAnnounce", "SkillSignIndex", "IsInheritCoolDown", "NeedSuccessiveCheck" }, null, null, null)
		}));
	}
}
