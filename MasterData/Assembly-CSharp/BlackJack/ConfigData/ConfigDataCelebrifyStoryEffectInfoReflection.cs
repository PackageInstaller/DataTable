using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlFZmZlY3RJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLvAQoiQ29uZmlnRGF0YUNlbGVicmlmeVN0\n            b3J5RWZmZWN0SW5mbxIKCgJJRBgCIAEoBRIRCglDb25kaXRvbnMYAyADKAUS\n            DAoERGVzYxgEIAEoCRI7CgtFZmZlY3RJbmZvcxgFIAMoCzImLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkNTdG9yeUVmZmVjdEluZm8SEQoJVHJpZ2dlRW5kGAYg\n            ASgFEgwKBFJhdGUYByABKAUSPgoLRXh0UmF0ZUluZm8YCCADKAsyKS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5DU0VmZmVjdEV4dFJhdGVJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryEffectInfo), ConfigDataCelebrifyStoryEffectInfo.Parser, new string[7] { "ID", "Conditons", "Desc", "EffectInfos", "TriggeEnd", "Rate", "ExtRateInfo" }, null, null, null)
		}));
	}
}
