using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.World.AutoTrigger;

public class AutoTriggerSystem : ISystem, IClass
{
	private EntityHandle m_EntityHandle;

	private Action<ICollisionProbe> m_OnCollisionProbeEnter;

	private Action<ICollisionProbe> m_OnCollisionProbeExit;

	private readonly HashSet<int> m_InRangeDetectorEntityIds = new HashSet<int>();

	private bool m_ShouldTrackInRangeEntities = true;

	private const string C_AUTO_TRIGGER_TAG = "autoTrigger";

	private const string C_AUTO_TRIGGER_ON_TAG = "autoTriggerOn";

	private const string C_AUTO_TRIGGER_OFF_TAG = "autoTriggerOff";

	private const ECollisionMask C_AUTO_TRIGGER_COLLISION_LAYER = (ECollisionMask)6;

	public string className { get; set; } = "AutoTriggerSystem";

	public bool isUpdateFrameAble { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		m_InRangeDetectorEntityIds.Clear();
		m_ShouldTrackInRangeEntities = true;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			MJLog.LogError("[AutoTriggerSystem] 初始化失败, 传入了一个 InvalidEntityHandle", ELogModule.WorldUnitGroup);
			return;
		}
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("[AutoTriggerSystem] 初始化失败, 并非 WorldItemEntity", ELogModule.WorldUnitGroup);
			return;
		}
		if (m_OnCollisionProbeEnter == null)
		{
			m_OnCollisionProbeEnter = OnCollisionProbeEnter;
		}
		if (m_OnCollisionProbeExit == null)
		{
			m_OnCollisionProbeExit = OnCollisionProbeExit;
		}
		if (!(worldItemEntity.model is ICollider collider))
		{
			return;
		}
		Collider collider2 = collider.GetCollider("autoTrigger");
		if (collider2 != null && collider2.name == "autoTrigger")
		{
			collider.AddCollisionProbeEnterHandler("autoTrigger", isTrigger: true, (ECollisionMask)6, m_OnCollisionProbeEnter);
			collider.AddCollisionProbeExitHandler("autoTrigger", isTrigger: true, (ECollisionMask)6, m_OnCollisionProbeExit);
			return;
		}
		Collider collider3 = collider.GetCollider("autoTriggerOn");
		Collider collider4 = collider.GetCollider("autoTriggerOff");
		m_ShouldTrackInRangeEntities = collider4 != null;
		if (collider3 != null)
		{
			collider.AddCollisionProbeEnterHandler("autoTriggerOn", isTrigger: true, (ECollisionMask)6, m_OnCollisionProbeEnter);
		}
		if (collider4 != null)
		{
			collider.AddCollisionProbeExitHandler("autoTriggerOff", isTrigger: true, (ECollisionMask)6, m_OnCollisionProbeExit);
		}
	}

	public void OnReset()
	{
		m_InRangeDetectorEntityIds.Clear();
		m_ShouldTrackInRangeEntities = true;
		if (TryGetWorldItemEntity(out var worldItemEntity) && worldItemEntity.model is ICollider collider)
		{
			if (m_OnCollisionProbeEnter != null)
			{
				collider.RemoveCollisionProbeEnterHandler(null, (ECollisionMask)6, m_OnCollisionProbeEnter);
			}
			if (m_OnCollisionProbeExit != null)
			{
				collider.RemoveCollisionProbeExitHandler(null, (ECollisionMask)6, m_OnCollisionProbeExit);
			}
		}
	}

	private int CheckNeedTrigger(ICollisionProbe probe)
	{
		if (!(probe is IEntityCollisionProbe { entityHandle: var entityHandle }))
		{
			return 0;
		}
		return (entityHandle?.GetEntity<HeroEntity>())?.data.entityId ?? 0;
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		int num = CheckNeedTrigger(probe);
		if (num == 0)
		{
			return;
		}
		if (!m_ShouldTrackInRangeEntities)
		{
			TriggerOnOffState(isOn: true);
			return;
		}
		bool flag = m_InRangeDetectorEntityIds.Count == 0;
		m_InRangeDetectorEntityIds.Add(num);
		if (flag && m_InRangeDetectorEntityIds.Count > 0)
		{
			TriggerOnOffState(isOn: true);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		int num = CheckNeedTrigger(probe);
		if (num != 0 && m_InRangeDetectorEntityIds.Remove(num) && m_InRangeDetectorEntityIds.Count == 0)
		{
			TriggerOnOffState(isOn: false);
		}
	}

	private void TriggerOnOffState(bool isOn)
	{
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			return;
		}
		ulong worldUnitId = worldItemEntity.data.worldUnitId;
		if (worldUnitId == 0L)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return;
		}
		WorldUnitVirtualStateComponent component = worldUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (component != null)
		{
			string text = "On";
			string text2 = "Off";
			string virtualState = component.GetVirtualState();
			if ((!(virtualState != text) || !(virtualState != text2)) && (isOn || !IsOffStateBlocked(worldUnit)))
			{
				component.SetVirtualState(isOn ? text : text2);
			}
		}
	}

	private bool IsOffStateBlocked(WorldUnit worldUnit)
	{
		return worldUnit.GetComponent<WorldUnitSwitchGroupSwitchComponent>()?.IsOnlyCanSwitchOn ?? false;
	}

	private void TryTriggerEvent(string expandParamKey, string actionDesc)
	{
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			return;
		}
		ulong worldUnitId = worldItemEntity.data.worldUnitId;
		if (worldUnitId == 0L)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldItemEntity.data.worldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			string expandParam = data.GetExpandParam(expandParamKey);
			if (!string.IsNullOrEmpty(expandParam))
			{
				AzurWorld.WorldUnitGroupManager.TriggerEvent(worldUnitId, EWorldUnitGroupEventType.ModifyVirtualStateEvent, expandParam);
			}
		}
	}

	private bool TryGetWorldItemEntity(out WorldItemEntity worldItemEntity)
	{
		worldItemEntity = null;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return false;
		}
		worldItemEntity = m_EntityHandle.entity as WorldItemEntity;
		return worldItemEntity != null;
	}

	private bool IsPhantomHero(HeroEntity heroEntity)
	{
		if (heroEntity == null)
		{
			return false;
		}
		if (heroEntity.data.isPhotoHero)
		{
			return false;
		}
		if (heroEntity.data.isPhantomHero)
		{
			return true;
		}
		return false;
	}
}
