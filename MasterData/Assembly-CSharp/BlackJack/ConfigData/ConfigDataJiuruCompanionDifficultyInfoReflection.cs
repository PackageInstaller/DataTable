using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuruCompanionDifficultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuruCompanionDifficultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhSml1cnVDb21wYW5pb25EaWZmaWN1bHR5SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ieAomQ29uZmlnRGF0YUppdXJ1Q29t\r\n            cGFuaW9uRGlmZmljdWx0eUluZm8SCgoCSUQYAiABKAUSDwoHR3JhZGVJZBgD\r\n            IAEoBRINCgVMZXZlbBgEIAEoBRIOCgZEcm9wSWQYBSABKAUSEgoKTmFtZVN0\r\n            cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuruCompanionDifficultyInfo), ConfigDataJiuruCompanionDifficultyInfo.Parser, new string[5] { "ID", "GradeId", "Level", "DropId", "NameStrKey" }, null, null, null)
		}));
	}
}
