using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlRXZlbnRJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLFAgoiQ29uZmlnRGF0YUNsaXF1ZUNoYWxs\r\n            ZW5nZUV2ZW50SW5mbxIKCgJJRBgCIAEoBRJDCgpDbGlxdWVUeXBlGAMgASgO\r\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVl\r\n            VHlwZRJHCg9DbGlxdWVFdmVudFR5cGUYBCABKA4yLi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5DbGlxdWVDaGFsbGVuZ2VFdmVudFR5cGUSGAoQQ29tcGxldGVD\r\n            b25kTGlzdBgFIAMoBRIWCg5Gb3JtYXRpb25Db3VudBgGIAEoBRIWCg5CYXR0\r\n            bGVBc3Npc3RJZBgHIAEoBRITCgtTdGFyR3JvdXBJZBgIIAEoBRISCgpOYW1l\r\n            U3RyS2V5GAkgASgJEhIKCkRlc2NTdHJLZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeEventInfo), ConfigDataCliqueChallengeEventInfo.Parser, new string[9] { "ID", "CliqueType", "CliqueEventType", "CompleteCondList", "FormationCount", "BattleAssistId", "StarGroupId", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
