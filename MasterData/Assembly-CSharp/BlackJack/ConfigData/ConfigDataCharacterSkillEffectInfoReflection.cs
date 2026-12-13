using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterSkillEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterSkillEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQ2hhcmFjdGVyU2tpbGxFZmZlY3RJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byK3AQoiQ29uZmlnRGF0YUNoYXJhY3RlclNr\n            aWxsRWZmZWN0SW5mbxIKCgJJRBgCIAEoBRIOCgZDaGFySWQYAyABKAUSDgoG\n            U3VmZml4GAQgASgJEgwKBEljb24YBSABKAkSDQoFRHJhbWEYBiABKAkSFwoP\n            Q29vcGVyYXRlQ2hhcklkGAcgASgFEhIKCk5hbWVTdHJLZXkYCCABKAkSGwoT\n            VW5Mb2NrRGVzVGV4dFN0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterSkillEffectInfo), ConfigDataCharacterSkillEffectInfo.Parser, new string[8] { "ID", "CharId", "Suffix", "Icon", "Drama", "CooperateCharId", "NameStrKey", "UnLockDesTextStrKey" }, null, null, null)
		}));
	}
}
