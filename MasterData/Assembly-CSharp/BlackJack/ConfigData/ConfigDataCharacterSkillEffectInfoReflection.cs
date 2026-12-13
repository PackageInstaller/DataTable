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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhcmFjdGVyU2tpbGxFZmZlY3RJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byK3AQoiQ29uZmlnRGF0YUNoYXJhY3RlclNr\r\n            aWxsRWZmZWN0SW5mbxIKCgJJRBgCIAEoBRIOCgZDaGFySWQYAyABKAUSDgoG\r\n            U3VmZml4GAQgASgJEgwKBEljb24YBSABKAkSDQoFRHJhbWEYBiABKAkSFwoP\r\n            Q29vcGVyYXRlQ2hhcklkGAcgASgFEhIKCk5hbWVTdHJLZXkYCCABKAkSGwoT\r\n            VW5Mb2NrRGVzVGV4dFN0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterSkillEffectInfo), ConfigDataCharacterSkillEffectInfo.Parser, new string[8] { "ID", "CharId", "Suffix", "Icon", "Drama", "CooperateCharId", "NameStrKey", "UnLockDesTextStrKey" }, null, null, null)
		}));
	}
}
