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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhTm92aWNlTWlzc2lvblJld2FyZEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIoQBCiFDb25maWdEYXRhTm92aWNlTWlzc2lv\r\n            blJld2FyZEluZm8SCgoCSUQYAiABKAUSFAoMTm92aWNlUG9pbnRzGAMgAygF\r\n            EhIKCkRyb3BSZXdhcmQYBCADKAUSEwoLRXh0cmFQb2ludHMYBSADKAUSFAoM\r\n            RXh0cmFSZXdhcmRzGAYgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNoviceMissionRewardInfo), ConfigDataNoviceMissionRewardInfo.Parser, new string[5] { "ID", "NovicePoints", "DropReward", "ExtraPoints", "ExtraRewards" }, null, null, null)
		}));
	}
}
