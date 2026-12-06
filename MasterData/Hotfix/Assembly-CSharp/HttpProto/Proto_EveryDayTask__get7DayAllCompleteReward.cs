using System;

namespace HttpProto;

[Serializable]
public class Proto_EveryDayTask__get7DayAllCompleteReward : Proto_Base
{
	public ProtoData_EveryDayTask__get7DayAllCompleteReward DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/target/reward" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
