using System;

namespace HttpProto;

[Serializable]
public class Proto_Activity_WorldBoss_Enter : Proto_Base
{
	public ProtoData_UseItem[] USE_ITEMLIST;

	public string ROOM_ID;

	public bool CT;

	public ProtoData_UseItem[] _USE_ITEMLIST => USE_ITEMLIST ?? new ProtoData_UseItem[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/worldboss/enterWorldBoss" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
