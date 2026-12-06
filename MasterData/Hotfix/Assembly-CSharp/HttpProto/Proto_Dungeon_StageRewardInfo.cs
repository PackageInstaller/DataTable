using System;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_StageRewardInfo : Proto_Base
{
	public ProtoData_Dungeon_StageRewardInfo DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/info" + SessionVarify.Get(), in_strArgs);
	}
}
