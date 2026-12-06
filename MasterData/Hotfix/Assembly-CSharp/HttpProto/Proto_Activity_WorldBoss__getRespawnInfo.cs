using System;

namespace HttpProto;

[Serializable]
public class Proto_Activity_WorldBoss__getRespawnInfo : Proto_Base
{
	public ProtoData_Activity_WorldBoss__getRespawnInfo RESPAWN_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/room/worldboss/getrelive" + SessionVarify.Get() + "/{0}/{1}", in_strArgs);
	}
}
