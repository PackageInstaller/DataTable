using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class EEPPlayMonsterAction : EEPEntityGroupAction
{
	private class EntityPerformData
	{
		public WorldEntity entity;

		public int performID;

		public bool isCompleted;
	}

	private string m_ActionName;

	private float m_WaitTime;

	private bool m_NeedAutoStop;

	private Dictionary<int, EntityPerformData> m_EntityPerformDataDict = new Dictionary<int, EntityPerformData>();

	private bool m_AllAnimCompleted;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPPlayMonsterActionData configEEPData = GetConfigEEPData<EEPPlayMonsterActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_ActionName = configEEPData.actionName;
		m_WaitTime = configEEPData.waitTime;
		m_NeedAutoStop = configEEPData.needAutoStop;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool flag = InitActionEntities(configEEPData, list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!flag)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!StartAllEntityPerformAction())
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_AllAnimCompleted = false;
		SetStatus(ECommonActionStatus.Running);
	}

	private bool StartAllEntityPerformAction()
	{
		m_EntityPerformDataDict.Clear();
		foreach (int entityId in m_EntityIdList)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity != null && aliveEntity.entity != null && aliveEntity.entity is WorldEntity { data: not null } worldEntity && !(worldEntity.data.unitConfig == null) && !(worldEntity.data.animator == null) && worldEntity.worldData.PerformProperty != null && !worldEntity.state.Paused)
			{
				int num = PresentationUtility.SyncSetPerformAction(aliveEntity, PresentationUtility.EPerformActionType.PlayAnimBySetInt, m_ActionName, 0f, m_WaitTime, hideHud: false, m_NeedAutoStop, OnEntityPerformEnd);
				if (num > 0)
				{
					EntityPerformData value = new EntityPerformData
					{
						entity = worldEntity,
						performID = num,
						isCompleted = false
					};
					m_EntityPerformDataDict.set_Item(entityId, value);
					AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
					entity.state.SetTrigger(entity.state.globalData.Perform);
				}
			}
		}
		return m_EntityPerformDataDict.Count > 0;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_AllAnimCompleted)
		{
			return;
		}
		bool flag = true;
		foreach (KeyValuePair<int, EntityPerformData> item in m_EntityPerformDataDict)
		{
			if (!item.Value.isCompleted)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			m_AllAnimCompleted = true;
			SetStatus(ECommonActionStatus.Success);
		}
	}

	private void OnEntityPerformEnd(int entityId, bool success)
	{
		if (m_EntityPerformDataDict.TryGetValue(entityId, out var value))
		{
			value.isCompleted = true;
			value.performID = 0;
		}
	}

	protected override void OnStop()
	{
		foreach (KeyValuePair<int, EntityPerformData> item in m_EntityPerformDataDict)
		{
			EntityPerformData value = item.Value;
			if (value.entity != null && value.entity.IsValid() && value.performID > 0)
			{
				PresentationUtility.SyncStopPerformAction(value.entity, value.performID);
				value.entity.state.SetTrigger(value.entity.state.globalData.Idle);
			}
		}
		m_EntityPerformDataDict.Clear();
		m_AllAnimCompleted = false;
		base.OnStop();
	}
}
