using System;

namespace HttpProto;

[Serializable]
public class Proto_Task_getList : Proto_Base
{
	public ProtoData_Task_List DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/task/list" + SessionVarify.Get(), in_strArgs);
	}
}
