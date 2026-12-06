using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Task_getTypeList
{
	public int[] history;

	public ProtoData_Task_getList[] task;

	public ProtoData_Task_getList[] _task => task ?? new ProtoData_Task_getList[0];
}
