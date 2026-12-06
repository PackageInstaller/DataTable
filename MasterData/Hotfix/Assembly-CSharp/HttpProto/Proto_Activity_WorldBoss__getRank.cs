using System;

namespace HttpProto;

[Serializable]
public class Proto_Activity_WorldBoss__getRank : Proto_Base
{
	public ProtoData_Activity_WorldBoss__getRank[] ROOM_RANK;

	public ProtoData_Activity_WorldBoss__getRank[] _ROOM_RANK => ROOM_RANK ?? new ProtoData_Activity_WorldBoss__getRank[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/worldboss/getrank" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
