using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenRoundChiefRelationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenRoundChiefRelationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhRmVuZ1NoZW5Sb3VuZENoaWVmUmVsYXRpb25JbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKoAgooQ29uZmlnRGF0YUZlbmdT\r\n            aGVuUm91bmRDaGllZlJlbGF0aW9uSW5mbxIKCgJJRBgCIAEoBRIPCgdDaGll\r\n            ZklkGAMgASgFEg8KB1JvdW5kSWQYBCABKAUSTAoUSW5pdFRyYWluaW5nUHJv\r\n            cGVydHkYBSADKAsyLi5CbGFja0phY2suQ29uZmlnRGF0YS5GZW5nU2hlblRy\r\n            YWluaW5nUHJvcGVydHkSGAoQTG9vcEJhdHRsZVNjZW5lcxgGIAMoBRIWCg5M\r\n            b29wQXNzaXN0TGlzdBgHIAMoBRInCh9Mb29wQXNzaXN0VHJhaW5pbmdTa2ls\r\n            bFBvb2xMaXN0GAggAygFEhAKCFNvbGRpZXJzGAkgAygFEhMKC1JlY29yZElt\r\n            YWdlGAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenRoundChiefRelationInfo), ConfigDataFengShenRoundChiefRelationInfo.Parser, new string[9] { "ID", "ChiefId", "RoundId", "InitTrainingProperty", "LoopBattleScenes", "LoopAssistList", "LoopAssistTrainingSkillPoolList", "Soldiers", "RecordImage" }, null, null, null)
		}));
	}
}
