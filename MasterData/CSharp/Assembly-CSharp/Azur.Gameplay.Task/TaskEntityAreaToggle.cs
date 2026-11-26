using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityAreaToggle : TaskEntityBase
{
	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskAreaToggleData contentData = GetContentData<TaskAreaToggleData>();
		if (contentData != null && contentData.areaConfigIds != null)
		{
			bool flag = contentData.operationType == 0;
			for (int i = 0; i < contentData.areaConfigIds.Count; i++)
			{
				int cfgId = contentData.areaConfigIds.get_Item(i);
				if (flag)
				{
					AzurWorld.areaManager.CreateWorldAreaUnit(cfgId);
				}
				else
				{
					AzurWorld.areaManager.RemoveWorldAreaUnit(cfgId);
				}
			}
		}
		StepOver();
		Complate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}
}
