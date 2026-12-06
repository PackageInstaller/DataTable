using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Task_getList
{
	public int status = 1;

	public int task_id;

	public ProtoData_Task_condData[] cond_list;

	public ProtoData_Task_condData[] _cond_list
	{
		get
		{
			return cond_list ?? new ProtoData_Task_condData[0];
		}
		set
		{
			cond_list = value;
		}
	}
}
