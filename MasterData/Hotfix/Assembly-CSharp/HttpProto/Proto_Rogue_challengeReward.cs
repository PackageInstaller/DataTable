using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_challengeReward : Proto_Base
{
	public ProtoData_Rogue_challengeReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/settle" + SessionVarify.Get(), in_strArgs);
	}
}
