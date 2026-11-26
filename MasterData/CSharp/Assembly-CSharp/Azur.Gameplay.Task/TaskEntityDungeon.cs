using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntityDungeon : TaskEntityBase
{
	public int m_CurrentCount;

	private int m_waitForLandingTimerId;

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

	private void AddEvent()
	{
	}

	private void StopWaitForLanding()
	{
		if (m_waitForLandingTimerId != 0)
		{
			TimerMgr.instance.Stop(m_waitForLandingTimerId);
			m_waitForLandingTimerId = 0;
		}
	}

	public override void Execute()
	{
		StopWaitForLanding();
		base.Execute();
		TaskCondDungeonData contentData = GetContentData<TaskCondDungeonData>();
		if (contentData.gotoDungeon && AzurWorld.TaskMgr.CanAutoEnterTaskDungeon(m_taskId, m_nodeId, contentData.dungeonId))
		{
			if (IsInAir())
			{
				m_waitForLandingTimerId = TimerMgr.instance.Repeat(OnWaitForLanding, 0.5f, -1, "TaskDungeonWaitForLanding");
				return;
			}
			TransferToDungeon(contentData);
		}
		StepOver();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		StopWaitForLanding();
		base.Complate();
	}

	public override void Delete()
	{
		StopWaitForLanding();
		base.Delete();
	}

	private bool IsInAir()
	{
		HeroEntity heroEntity = EntityManager.ControllingEntity?.entity as HeroEntity;
		if (heroEntity?.data != null && heroEntity.state != null && heroEntity.data.entityType != EEntityType.Mount && !heroEntity.state.IsSwimming())
		{
			return !heroEntity.data.characterControlProperty.IsGrounded();
		}
		return false;
	}

	private void OnWaitForLanding(float deltaTime)
	{
		if (!GetState() || IsStepOver() || IsComplate() || AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			StopWaitForLanding();
		}
		else if (!IsInAir())
		{
			StopWaitForLanding();
			RegisterLinstener(Execute);
		}
	}

	private void TransferToDungeon(TaskCondDungeonData data)
	{
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (!(data2 != null))
		{
			return;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				string data3 = cond.ShowMsg();
				AzurWorld.FlymsgManager.ShowNormalMsg(data3);
			}
		}
		else if (AzurWorld.DungeonMgr.DungeonID != data.dungeonId)
		{
			int taskId = m_taskId;
			int nodeId = m_nodeId;
			int dungeonId = data.dungeonId;
			AzurWorld.DungeonMgr.CreateDungeon(data2.doorId, data2.dungeonGroupOrder, () =>
			{
				AzurWorld.TaskMgr.OnAutoEnterTaskDungeonCreated(taskId, nodeId, dungeonId);
			});
		}
	}
}
