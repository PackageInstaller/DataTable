using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharGodDemonLinkSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharGodDemonLinkSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhckdvZERlbW9uTGlua1Nsb3RJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJYCiJDb25maWdEYXRhQ2hhckdvZERlbW9u\r\n            TGlua1Nsb3RJbmZvEgoKAklEGAIgASgFEhIKClVuTG9ja1N0YXIYAyABKAUS\r\n            EgoKUmF0aW9JbmZvcxgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharGodDemonLinkSlotInfo), ConfigDataCharGodDemonLinkSlotInfo.Parser, new string[3] { "ID", "UnLockStar", "RatioInfos" }, null, null, null)
		}));
	}
}
