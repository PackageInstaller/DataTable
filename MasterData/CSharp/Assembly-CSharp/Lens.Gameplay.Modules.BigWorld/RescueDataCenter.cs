using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RescueDataCenter
{
	private HashSet<int> m_CanRescueEntity = new HashSet<int>();

	private int m_CurNeareast = -1;

	private int m_CurRescueEntityId = -1;

	private float CanRescueAngleCos = 120f;

	private float CanRescueDisSqr = 25f;

	public int CurrentHelpTargetId
	{
		get
		{
			if (!IsLocking)
			{
				return m_CurNeareast;
			}
			return m_CurRescueEntityId;
		}
	}

	public EntityHandle CurrentHelpTarget => EntityManager.GetEntity(CurrentHelpTargetId);

	public bool IsLocking => m_CurRescueEntityId > 0;

	public void Create()
	{
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.RescueOtherBtnPress, OnPressRescueBtn);
		CanRescueAngleCos = math.cos(BattleConfigManager.Data.rescueInteractAngle / 2f);
		CanRescueDisSqr = BattleConfigManager.Data.rescueInteractDistance * BattleConfigManager.Data.rescueInteractDistance;
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.AddKeyListener(EInputKeyType.EMainInteraction, OnMainInteraction);
		}
	}

	public void Dispose()
	{
		m_CurNeareast = -1;
		m_CanRescueEntity.Clear();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.RescueOtherBtnPress, OnPressRescueBtn);
		InputManager.RemoveKeyListener(EInputKeyType.EMainInteraction, OnMainInteraction);
	}

	public void AddCanRescueEntity(int entityId)
	{
		m_CanRescueEntity.Add(entityId);
	}

	public void RemoveCanRescueEntity(int entityId)
	{
		m_CanRescueEntity.Remove(entityId);
	}

	public void SetLockingTarget(int entityId)
	{
		m_CurRescueEntityId = entityId;
	}

	public void Update()
	{
		EntityHandle entityHandle = AzurWorld.playerMgr?.myPlayerData?.playerEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return;
		}
		HeroEntity heroEntity = entityHandle.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return;
		}
		if (IsLocking)
		{
			bool flag = true;
			if (!IsRescueTargetValid(m_CurRescueEntityId, out var entity))
			{
				flag = false;
			}
			else
			{
				Vector3 vector = entity.data.transform.position - heroEntity.transform.position;
				float sqrMagnitude = vector.sqrMagnitude;
				if (math.dot(vector, heroEntity.transform.forward) < CanRescueAngleCos)
				{
					flag = false;
				}
				if (sqrMagnitude > CanRescueDisSqr)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				m_CurRescueEntityId = -1;
				heroEntity.state.SetBool(heroEntity.state.globalData.Rescue, v: false);
			}
			return;
		}
		int num = -1;
		float num2 = float.MaxValue;
		foreach (int item in m_CanRescueEntity)
		{
			if (IsRescueTargetValid(item, out var entity2))
			{
				Vector3 vector2 = entity2.data.transform.position - heroEntity.transform.position;
				float sqrMagnitude2 = vector2.sqrMagnitude;
				if (!(math.dot(vector2, heroEntity.transform.forward) < CanRescueAngleCos) && !(sqrMagnitude2 > CanRescueDisSqr) && sqrMagnitude2 < num2)
				{
					num2 = sqrMagnitude2;
					num = item;
				}
			}
		}
		if (num != m_CurNeareast)
		{
			m_CurNeareast = num;
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.CanRescueOtherChange);
		}
	}

	private static bool IsRescueTargetValid(int entityId, out AliveEntity entity)
	{
		entity = EntityManager.GetEntity(entityId)?.entity as AliveEntity;
		if (entity == null)
		{
			return false;
		}
		if (entity.state.currentFsmStateType != EFsmStateType.OverHurt)
		{
			return false;
		}
		return true;
	}

	private void OnPressRescueBtn(EBattleEvents id, VarList args)
	{
		bool enter = args.GetBool(0);
		TryRescue(enter);
	}

	private void OnMainInteraction(bool down)
	{
		TryRescue(down);
	}

	private void TryRescue(bool enter)
	{
		if (!((AzurWorld.playerMgr.myPlayerData?.playerEntity.GetEntity<PlayerEntity>())?.data?.controllingEntity.entity is HeroEntity heroEntity))
		{
			return;
		}
		if (enter && !IsLocking)
		{
			if (IsRescueTargetValid(m_CurNeareast, out var _) && heroEntity.isAlive && heroEntity.state.IsIdleOrMoving())
			{
				heroEntity.state.SetBool(heroEntity.state.globalData.Rescue, v: true);
			}
		}
		else if (heroEntity.state.currentFsmStateType == EFsmStateType.RescueUp)
		{
			heroEntity.state.SetBool(heroEntity.state.globalData.Rescue, v: false);
		}
	}
}
