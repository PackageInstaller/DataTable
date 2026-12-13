using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNoviceMissionRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNoviceMissionRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhTm92aWNlTWlzc2lvblJld2FyZEluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIoQBCiFDb25maWdEYXRhTm92aWNlTWlzc2lv\n            blJld2FyZEluZm8SCgoCSUQYAiABKAUSFAoMTm92aWNlUG9pbnRzGAMgAygF\n            EhIKCkRyb3BSZXdhcmQYBCADKAUSEwoLRXh0cmFQb2ludHMYBSADKAUSFAoM\n            RXh0cmFSZXdhcmRzGAYgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNoviceMissionRewardInfo), ConfigDataNoviceMissionRewardInfo.Parser, new string[5] { "ID", "NovicePoints", "DropReward", "ExtraPoints", "ExtraRewards" }, null, null, null)
		}));
	}
}
