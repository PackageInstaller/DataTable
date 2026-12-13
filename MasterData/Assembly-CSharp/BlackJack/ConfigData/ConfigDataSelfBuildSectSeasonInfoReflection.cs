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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFNlYXNvbkluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIswCCiFDb25maWdEYXRhU2VsZkJ1aWxkU2Vj\n            dFNlYXNvbkluZm8SCgoCSUQYAiABKAUSGAoQUGxheU9mZlNlYXNvbk51bRgD\n            IAEoBRIXCg9TZWFzb25TdGFydFRpbWUYBCABKAkSGAoQU2Vhc29uUmV3YXJk\n            VGltZRgFIAEoCRIbChNTZWFzb25SZXdhcmRFbmRUaW1lGAYgASgJEhgKEFNl\n            YXNvbkZpbmlzaFRpbWUYByABKAkSFgoORW1iYXR0bGVEcm9wSWQYCCABKAUS\n            FAoMRW1iYXR0bGVDaXR5GAkgAygFEhAKCE9yZ2FuSWRzGAogAygFEg8KB01h\n            cFBhdGgYCyABKAkSGAoQV2Vla2x5TWlzc2lvbklkcxgMIAMoBRIYChBTZWFz\n            b25NaXNzaW9uSWRzGA0gAygFEhIKCkRlc2NTdHJLZXkYDiABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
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
