using System;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessNpcIdData_TaskCreate : DormProcessNpcIdData
{
	public int taskId;

	public override EDormProcessNpcIdType npcIdType => EDormProcessNpcIdType.TaskCreate;
}
