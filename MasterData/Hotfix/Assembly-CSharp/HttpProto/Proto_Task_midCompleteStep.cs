using System;

namespace HttpProto;

[Serializable]
public class Proto_Task_midCompleteStep : Proto_Base
{
	public ProtoData_Task_midComplete DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/completed" + SessionVarify.Get() + "/{0}", in_strArgs);
	}
}
