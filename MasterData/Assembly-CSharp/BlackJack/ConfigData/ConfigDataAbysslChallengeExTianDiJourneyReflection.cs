using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeExTianDiJourneyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeExTianDiJourneyReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlRXhUaWFuRGlKb3VybmV5LnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ0CihDb25maWdEYXRhQWJ5c3Ns\r\n            Q2hhbGxlbmdlRXhUaWFuRGlKb3VybmV5EgoKAklEGAIgASgFEhAKCEl0ZW1J\r\n            Y29uGAMgASgJEhYKDlNob3dUZXh0U3RyS2V5GAQgASgJEhIKCk5hbWVTdHJL\r\n            ZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeExTianDiJourney), ConfigDataAbysslChallengeExTianDiJourney.Parser, new string[4] { "ID", "ItemIcon", "ShowTextStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
