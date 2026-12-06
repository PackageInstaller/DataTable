using System;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_Reward_Season : Proto_Base
{
	public ProtoData_NewAbyss_SeasonReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/reward/season" + SessionVarify.Get(), in_strArgs);
	}
}
