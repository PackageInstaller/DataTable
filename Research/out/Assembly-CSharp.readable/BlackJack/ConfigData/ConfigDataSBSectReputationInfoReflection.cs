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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU0JTZWN0UmVwdXRhdGlvbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIokCCh5Db25maWdEYXRhU0JTZWN0UmVwdXRhdGlv\r\n            bkluZm8SCgoCSUQYAiABKAUSEAoIU2Vhc29uSWQYAyABKAUSDQoFTGV2ZWwY\r\n            BCABKAUSCwoDRXhwGAUgASgFEg4KBlJld2FyZBgGIAEoBRJFCg5VbmxvY2tG\r\n            dW5jdGlvbhgHIAMoCzItLkJsYWNrSmFjay5Db25maWdEYXRhLlNCU1JlcHV0\r\n            YXRpb25VbmxvY2tJbmZvEg8KB1F1YWxpdHkYCCABKAkSEgoKTmFtZVN0cktl\r\n            eRgJIAEoCRIXCg9MZXZlbE5hbWVTdHJLZXkYCiABKAkSGAoQVW5sb2NrRGVz\r\n            Y1N0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectReputationInfo), ConfigDataSBSectReputationInfo.Parser, new string[10] { "ID", "SeasonId", "Level", "Exp", "Reward", "UnlockFunction", "Quality", "NameStrKey", "LevelNameStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
