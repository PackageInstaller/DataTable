using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryOriginInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryOriginInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlPcmlnaW5JbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKTAgoiQ29uZmlnRGF0YUNlbGVicmlmeVN0\r\n            b3J5T3JpZ2luSW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElEGAMgASgFEhgK\r\n            EFVubG9ja0NvbmRpdGlvbnMYBCADKAUSFwoPT3JpZ2luRWZmZWN0SWRzGAUg\r\n            AygFEhMKC09yZ2luUG9pbnRzGAYgASgFEhMKC0NvbmZsaWN0SWRzGAcgAygF\r\n            EiwKBlJhcml0eRgIIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0\r\n            eRIRCglEaWZmR3JvdXAYCSADKAUSGAoQT3JpZ2luTmFtZVN0cktleRgKIAEo\r\n            CRIYChBPcmlnaW5EZXNjU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryOriginInfo), ConfigDataCelebrifyStoryOriginInfo.Parser, new string[10] { "ID", "GroupID", "UnlockConditions", "OriginEffectIds", "OrginPoints", "ConflictIds", "Rarity", "DiffGroup", "OriginNameStrKey", "OriginDescStrKey" }, null, null, null)
		}));
	}
}
