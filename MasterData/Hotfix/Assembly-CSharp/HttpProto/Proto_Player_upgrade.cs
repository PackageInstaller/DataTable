using System;

namespace HttpProto;

[Serializable]
public class Proto_Player_upgrade : Proto_Base
{
	public ProtoData_UpgradeReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/update/level" + SessionVarify.Get(), in_strArgs);
	}
}
