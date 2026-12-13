using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQmFvUWluZ1RpYW5DaGFyYWN0ZXJJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byKvAQoiQ29uZmlnRGF0YUJhb1FpbmdUaWFu\n            Q2hhcmFjdGVySW5mbxIKCgJJRBgCIAEoBRI3CgpVbmxvY2tDb25kGAMgAygL\n            MiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxITCgtDaGFy\n            YWN0ZXJJRBgEIAEoBRIbChNDaGFyYWN0ZXJOYW1lU3RyS2V5GAUgASgJEhIK\n            CkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianCharacterInfo), ConfigDataBaoQingTianCharacterInfo.Parser, new string[5] { "ID", "UnlockCond", "CharacterID", "CharacterNameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
