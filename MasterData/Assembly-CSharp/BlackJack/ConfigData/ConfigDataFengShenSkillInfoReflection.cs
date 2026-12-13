using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmVuZ1NoZW5Ta2lsbEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIoABChtDb25maWdEYXRhRmVuZ1NoZW5Ta2lsbEluZm8S\r\n            CgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEg8KB1JvdW5kSWQYBCABKAUS\r\n            DQoFTGV2ZWwYBSABKAUSDgoGU2tpbGxzGAYgAygFEhUKDVBhc3NpdmVTa2ls\r\n            bHMYByADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenSkillInfo), ConfigDataFengShenSkillInfo.Parser, new string[6] { "ID", "CharId", "RoundId", "Level", "Skills", "PassiveSkills" }, null, null, null)
		}));
	}
}
