using System.Collections;
using Azur.Gameplay.Core.GameCoroutine;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemControlSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_EntityHandle;

	private WorldItemController m_WorldItemCtrl;

	private long m_ActiveObjCoroutineId;

	public override bool staticUpdateCondition => m_WorldItemCtrl.NeedUpdate();

	public override bool staticBeforeUpdateCondition => m_WorldItemCtrl.NeedBeforeUpdate();

	public override bool staticLateUpdateCondition => false;

	private WorldEntity m_WorldEntity => m_EntityHandle?.GetEntity<WorldEntity>();

	public override string className { get; set; } = "WorldItemControlSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	public override void OnReset()
	{
		if (m_ActiveObjCoroutineId > 0)
		{
			CoroutineManager.Stop(m_ActiveObjCoroutineId);
			m_ActiveObjCoroutineId = 0L;
		}
		if ((bool)m_WorldItemCtrl)
		{
			m_WorldItemCtrl.Reset();
			m_WorldItemCtrl = null;
		}
		m_WorldEntity.worldData.WorldItemContrl = null;
		m_EntityHandle = null;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_WorldItemCtrl = m_WorldEntity.model.Get<WorldItemController>();
		if (m_WorldItemCtrl.m_InitActiveGameObjectList.Count > 0)
		{
			m_ActiveObjCoroutineId = CoroutineManager.Start(InitActiveGameObject());
		}
		m_WorldItemCtrl.Init();
		m_WorldItemCtrl.ApplyInitOffsetFromExpandParams(m_WorldEntity.worldData.worldMapId, m_WorldEntity.worldData.worldId);
		m_WorldEntity.worldData.WorldItemContrl = m_WorldItemCtrl;
	}

	public override void OnBeforeUpdate()
	{
		if ((bool)m_WorldItemCtrl)
		{
			m_WorldItemCtrl.PreTick(m_WorldEntity.deltaTime);
		}
	}

	private IEnumerator InitActiveGameObject()
	{
		foreach (GameObject go in m_WorldItemCtrl.m_InitActiveGameObjectList)
		{
			yield return Yielder.endOfFrame;
			go.SetActive(value: true);
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if ((bool)m_WorldItemCtrl)
		{
			m_WorldItemCtrl.Tick(deltaTime);
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		return m_WorldItemCtrl.CheckUpdateDirty();
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = m_WorldItemCtrl.CheckUpdateDirty();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (!m_WorldItemCtrl)
		{
			return;
		}
		switch (type)
		{
		case ETransmitType.Pause:
			m_WorldItemCtrl.Pause();
			break;
		case ETransmitType.Resume:
			m_WorldItemCtrl.Resume();
			break;
		case ETransmitType.ChangeModelActiveState:
			if (m_WorldEntity.data.controlProperty.show)
			{
				m_WorldItemCtrl.Show();
			}
			else
			{
				m_WorldItemCtrl.Hide();
			}
			break;
		case ETransmitType.AOILevelChange:
			m_WorldItemCtrl.RefreshAOILevel(m_WorldEntity.worldData.aoiLevel);
			break;
		}
	}
}
