using System;

namespace HttpProto;

[Serializable]
public class Proto_Dungeon_getDungeonHistory : Proto_Base
{
	public ProtoData_Dungeon_getDungeonHistory DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/list" + SessionVarify.Get(), in_strArgs);
	}
}
