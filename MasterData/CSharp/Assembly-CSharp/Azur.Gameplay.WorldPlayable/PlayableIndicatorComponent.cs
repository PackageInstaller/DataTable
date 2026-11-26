using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableIndicatorComponent : PlayableUnitComponent
{
	private PlayableIndicatorData m_IndicatorData;

	private List<(WorldUnitInstanceComponent comp, bool isPass)> m_IndicatorUnitComps = new List<(WorldUnitInstanceComponent, bool)>();

	private EntityHandle m_CurIndicatorEntityHandle;

	public event Action OnAllIndicatorsCompleted;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		HideIndicator();
		m_IndicatorUnitComps.Clear();
	}

	public override void OnPlayableStart()
	{
	}

	public override void OnPlayableStop()
	{
		HideIndicator();
		m_IndicatorUnitComps.Clear();
		base.OnPlayableStop();
	}

	public override void OnPlayableReset()
	{
		ResetIndicator();
		m_IndicatorUnitComps.Clear();
		base.OnPlayableReset();
	}

	public PlayableIndicatorComponent SetData(PlayableIndicatorData data)
	{
		m_IndicatorData = data;
		return this;
	}

	public bool IsTrackingLastTarget()
	{
		if (m_IndicatorData.indicatorType != EPlayableIndicatorType.Sequence)
		{
			return false;
		}
		if (m_IndicatorUnitComps.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < m_IndicatorUnitComps.Count - 1; i++)
		{
			if (!m_IndicatorUnitComps.get_Item(i).Item2)
			{
				return false;
			}
		}
		return true;
	}

	public void RestartIndicator()
	{
		ResetIndicator();
		UpdateIndicatorUI();
	}

	public void ResetIndicator()
	{
		for (int i = 0; i < m_IndicatorUnitComps.Count; i++)
		{
			m_IndicatorUnitComps.set_Item(i, (m_IndicatorUnitComps.get_Item(i).Item1, false));
		}
	}

	public void HideIndicator()
	{
		if (m_CurIndicatorEntityHandle != null && m_CurIndicatorEntityHandle.IsValid())
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_CurIndicatorEntityHandle.entity.data.entityId);
		}
		m_CurIndicatorEntityHandle = null;
	}

	public void ShowIndicator()
	{
		if (string.IsNullOrEmpty(m_IndicatorData.tagName))
		{
			MJLog.LogError("[PlayableIndicator] tag name is empty, playableUnitId={0}", playableUnit.id, ELogModule.Playable);
			return;
		}
		m_IndicatorUnitComps.Clear();
		if (playableUnit.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList.Clear();
			if (playableUnit.TryGetPlayableObjects(m_IndicatorData.tagName, ref resultList))
			{
				foreach (PlayableObjectBase item2 in resultList)
				{
					if (!(item2 is PlayableObjectSpawner { sealedUnit: var sealedUnit }))
					{
						continue;
					}
					AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
					if (azurUnitInstanceComponentBase != null && azurUnitInstanceComponentBase is WorldUnitInstanceComponent item)
					{
						m_IndicatorUnitComps.Add((item, false));
						if (azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created)
						{
							OnEventOnInstanceCreated(azurUnitInstanceComponentBase);
							continue;
						}
						azurUnitInstanceComponentBase.EventOnInstanceCreated += OnEventOnInstanceCreated;
						azurUnitInstanceComponentBase.EventOnInstanceDestroy += OnEventOnInstanceDestroy;
						azurUnitInstanceComponentBase.CreateInstance();
					}
				}
			}
			AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		}
		else
		{
			MJLog.LogError("[PlayableIndicator] must use new playable framework, playableUnitId={0}", playableUnit.id, ELogModule.Playable);
		}
	}

	private void OnEventOnInstanceCreated(AzurUnitInstanceComponentBase graphComp)
	{
		graphComp.EventOnInstanceCreated -= OnEventOnInstanceCreated;
		WorldUnitInstanceComponent worldUnitComp = graphComp as WorldUnitInstanceComponent;
		if (worldUnitComp == null || worldUnitComp.entity == null || !worldUnitComp.entity.IsValid())
		{
			return;
		}
		if (worldUnitComp.entity.model is ItemModelControl itemModelControl)
		{
			foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
			{
				if (!(triggerCallback == null))
				{
					triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, (ICollisionProbe probe) =>
					{
						InternalOnEntranceEnter(probe, worldUnitComp);
					});
				}
			}
		}
		UpdateIndicatorUI();
	}

	private void OnEventOnInstanceDestroy(AzurUnitInstanceComponentBase graphComp)
	{
		graphComp.EventOnInstanceCreated -= OnEventOnInstanceCreated;
		graphComp.EventOnInstanceDestroy -= OnEventOnInstanceDestroy;
	}

	private void InternalOnEntranceEnter(ICollisionProbe probe, AzurUnitInstanceComponentBase graphComp)
	{
		if (graphComp == null || graphComp.belongObject == null || !(graphComp is WorldUnitInstanceComponent { entityHandle: not null } worldUnitInstanceComponent))
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_IndicatorUnitComps.Count; i++)
		{
			if (m_IndicatorUnitComps.get_Item(i).Item1.entityHandle == worldUnitInstanceComponent.entityHandle)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return;
		}
		if (m_IndicatorData.indicatorType == EPlayableIndicatorType.Nearest)
		{
			for (int j = 0; j <= num; j++)
			{
				(WorldUnitInstanceComponent, bool) tuple = m_IndicatorUnitComps.get_Item(j);
				if (!tuple.Item2)
				{
					m_IndicatorUnitComps.set_Item(j, (tuple.Item1, true));
					break;
				}
			}
		}
		else if (m_IndicatorData.indicatorType == EPlayableIndicatorType.Sequence && m_CurIndicatorEntityHandle == worldUnitInstanceComponent.entityHandle)
		{
			m_IndicatorUnitComps.set_Item(num, (m_IndicatorUnitComps.get_Item(num).Item1, true));
		}
		UpdateIndicatorUI();
	}

	private void UpdateIndicatorUI()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		EntityHandle entityHandle = null;
		for (int i = 0; i < m_IndicatorUnitComps.Count; i++)
		{
			(WorldUnitInstanceComponent, bool) tuple = m_IndicatorUnitComps.get_Item(i);
			if (tuple.Item1.entityHandle == null)
			{
				break;
			}
			if (!tuple.Item2 && tuple.Item1.entityHandle.IsValid())
			{
				entityHandle = tuple.Item1.entityHandle;
				break;
			}
		}
		if (entityHandle == null)
		{
			if (m_CurIndicatorEntityHandle != null)
			{
				HideIndicator();
			}
			OnAllIndicatorsCompleted?.Invoke();
			return;
		}
		if (m_CurIndicatorEntityHandle == null || (m_CurIndicatorEntityHandle != null && m_CurIndicatorEntityHandle.IsValid() && m_CurIndicatorEntityHandle.entity.data.entityId != entityHandle.entity.data.entityId))
		{
			if (m_CurIndicatorEntityHandle != null)
			{
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_CurIndicatorEntityHandle.entity.data.entityId);
			}
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, 9999999f, m_IndicatorData.iconCfgId);
		}
		m_CurIndicatorEntityHandle = entityHandle;
	}
}
