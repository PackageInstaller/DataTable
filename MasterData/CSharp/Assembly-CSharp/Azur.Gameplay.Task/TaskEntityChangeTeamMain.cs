using System;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityChangeTeamMain : TaskEntityBase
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
		TaskChangeTeamMain contentData = GetContentData<TaskChangeTeamMain>();
		if (contentData.mainId != 0)
		{
			int heroIndexByConfigIdx = AzurWorld.formationMgr.GetHeroIndexByConfigIdx(contentData.mainId);
			if (heroIndexByConfigIdx >= 0)
			{
				AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(heroIndexByConfigIdx, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Task);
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
