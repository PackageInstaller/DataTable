using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectReputationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectReputationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhU0JTZWN0UmVwdXRhdGlvbkluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIokCCh5Db25maWdEYXRhU0JTZWN0UmVwdXRhdGlv\n            bkluZm8SCgoCSUQYAiABKAUSEAoIU2Vhc29uSWQYAyABKAUSDQoFTGV2ZWwY\n            BCABKAUSCwoDRXhwGAUgASgFEg4KBlJld2FyZBgGIAEoBRJFCg5VbmxvY2tG\n            dW5jdGlvbhgHIAMoCzItLkJsYWNrSmFjay5Db25maWdEYXRhLlNCU1JlcHV0\n            YXRpb25VbmxvY2tJbmZvEg8KB1F1YWxpdHkYCCABKAkSEgoKTmFtZVN0cktl\n            eRgJIAEoCRIXCg9MZXZlbE5hbWVTdHJLZXkYCiABKAkSGAoQVW5sb2NrRGVz\n            Y1N0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectReputationInfo), ConfigDataSBSectReputationInfo.Parser, new string[10] { "ID", "SeasonId", "Level", "Exp", "Reward", "UnlockFunction", "Quality", "NameStrKey", "LevelNameStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
