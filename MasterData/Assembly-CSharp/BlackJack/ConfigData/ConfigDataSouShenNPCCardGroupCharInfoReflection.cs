using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenNPCCardGroupCharInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenNPCCardGroupCharInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU291U2hlbk5QQ0NhcmRHcm91cENoYXJJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJ5CiVDb25maWdEYXRhU291U2hlbk5Q\n            Q0NhcmRHcm91cENoYXJJbmZvEgoKAklEGAIgASgFEg4KBkNhcmRJZBgDIAEo\n            BRIQCghTa2lsbElkMRgEIAEoBRIQCghTa2lsbElkMhgFIAEoBRIQCghTa2ls\n            bElkMxgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenNPCCardGroupCharInfo), ConfigDataSouShenNPCCardGroupCharInfo.Parser, new string[5] { "ID", "CardId", "SkillId1", "SkillId2", "SkillId3" }, null, null, null)
		}));
	}
}
