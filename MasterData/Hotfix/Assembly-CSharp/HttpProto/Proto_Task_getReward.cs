using System;

namespace HttpProto;

[Serializable]
public class Proto_Task_getReward : Proto_Base
{
	public int STEP_ID;

	public ProtoData_Item[] TASK_REWARD;

	public int MAIL;

	public ProtoData_Item[] _TASK_REWARD => TASK_REWARD ?? new ProtoData_Item[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/reward" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
