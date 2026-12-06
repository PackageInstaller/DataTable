using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Task_compList
{
	public int taskId;

	public int score;

	public ProtoData_Item[] reward;

	public int playerExp;

	public ProtoData_Item[] _reward => reward ?? new ProtoData_Item[0];
}
