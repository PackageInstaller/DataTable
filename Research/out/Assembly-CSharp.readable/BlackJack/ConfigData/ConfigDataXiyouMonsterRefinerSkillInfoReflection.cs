using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouMonsterRefinerSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouMonsterRefinerSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhWGl5b3VNb25zdGVyUmVmaW5lclNraWxsSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iYwomQ29uZmlnRGF0YVhpeW91TW9u\r\n            c3RlclJlZmluZXJTa2lsbEluZm8SCgoCSUQYAiABKAUSEgoKTmFtZVN0cktl\r\n            eRgDIAEoCRIZChFEZXNjcmlwdGlvblN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouMonsterRefinerSkillInfo), ConfigDataXiyouMonsterRefinerSkillInfo.Parser, new string[3] { "ID", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
