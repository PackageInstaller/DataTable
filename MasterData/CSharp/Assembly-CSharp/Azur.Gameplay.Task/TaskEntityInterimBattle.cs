using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityInterimBattle : TaskEntityBase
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
		base.RegisterLinstener(TryToExecute);
	}

	public void OnBattleWinCallBack(bool isBattle)
	{
		TaskCondInterimBattleData contentData = GetContentData<TaskCondInterimBattleData>();
		m_taskStore.ReqDoTaskStep(contentData.conditionId, 0, m_taskId);
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}

	protected override void TryToExecute()
	{
		TaskCondInterimBattleData contentData = GetContentData<TaskCondInterimBattleData>();
		WorldAdapter.CreatInterimBattleData(contentData.heroTeam, contentData.configBattleId, OnBattleWinCallBack);
		StepOver();
	}
}
