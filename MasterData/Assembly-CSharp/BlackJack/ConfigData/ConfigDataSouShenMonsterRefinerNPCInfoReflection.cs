using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenMonsterRefinerNPCInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenMonsterRefinerNPCInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhU291U2hlbk1vbnN0ZXJSZWZpbmVyTlBDSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iwQEKJkNvbmZpZ0RhdGFTb3VTaGVu\n            TW9uc3RlclJlZmluZXJOUENJbmZvEgoKAklEGAIgASgFEhYKDk1vbnN0ZXJS\n            ZWZpbmVyGAMgASgFEhYKDk5QQ0NhcmRHcm91cElkGAQgASgFEhsKE05wY0Nh\n            cmRBY3Rpb25JZExpc3QYBSADKAUSDwoHQWN0b3JBaRgGIAEoBRISCgpOYW1l\n            U3RyS2V5GAcgASgJEhkKEURlc2NyaXB0aW9uU3RyS2V5GAggASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenMonsterRefinerNPCInfo), ConfigDataSouShenMonsterRefinerNPCInfo.Parser, new string[7] { "ID", "MonsterRefiner", "NPCCardGroupId", "NpcCardActionIdList", "ActorAi", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
