using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationLeaderSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationLeaderSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhR0RUcmlidWxhdGlvbkxlYWRlclNraWxsSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i2wEKJkNvbmZpZ0RhdGFHRFRyaWJ1\n            bGF0aW9uTGVhZGVyU2tpbGxJbmZvEgoKAklEGAIgASgFEjcKClVubG9ja0Nv\n            bmQYAyADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZv\n            Eg0KBUJ1ZklkGAQgASgFEhEKCVNraWxsSWNvbhgFIAEoCRIXCg9Ta2lsbE5h\n            bWVTdHJLZXkYBiABKAkSFwoPU2tpbGxEZXNjU3RyS2V5GAcgASgJEhgKEFVu\n            bG9ja0Rlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationLeaderSkillInfo), ConfigDataGDTribulationLeaderSkillInfo.Parser, new string[7] { "ID", "UnlockCond", "BufId", "SkillIcon", "SkillNameStrKey", "SkillDescStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
