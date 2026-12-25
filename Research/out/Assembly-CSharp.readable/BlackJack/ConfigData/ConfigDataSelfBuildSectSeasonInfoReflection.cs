using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFNlYXNvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIswCCiFDb25maWdEYXRhU2VsZkJ1aWxkU2Vj\r\n            dFNlYXNvbkluZm8SCgoCSUQYAiABKAUSGAoQUGxheU9mZlNlYXNvbk51bRgD\r\n            IAEoBRIXCg9TZWFzb25TdGFydFRpbWUYBCABKAkSGAoQU2Vhc29uUmV3YXJk\r\n            VGltZRgFIAEoCRIbChNTZWFzb25SZXdhcmRFbmRUaW1lGAYgASgJEhgKEFNl\r\n            YXNvbkZpbmlzaFRpbWUYByABKAkSFgoORW1iYXR0bGVEcm9wSWQYCCABKAUS\r\n            FAoMRW1iYXR0bGVDaXR5GAkgAygFEhAKCE9yZ2FuSWRzGAogAygFEg8KB01h\r\n            cFBhdGgYCyABKAkSGAoQV2Vla2x5TWlzc2lvbklkcxgMIAMoBRIYChBTZWFz\r\n            b25NaXNzaW9uSWRzGA0gAygFEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectSeasonInfo), ConfigDataSelfBuildSectSeasonInfo.Parser, new string[13]
			{
				"ID", "PlayOffSeasonNum", "SeasonStartTime", "SeasonRewardTime", "SeasonRewardEndTime", "SeasonFinishTime", "EmbattleDropId", "EmbattleCity", "OrganIds", "MapPath",
				"WeeklyMissionIds", "SeasonMissionIds", "DescStrKey"
			}, null, null, null)
		}));
	}
}
