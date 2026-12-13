using System;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneGBuf : SceneActorBase
{
	private ColliderFlagComponent m_colliderFlagComponent;

	private BattleSceneUnitMaterialSet m_battleSceneUnitMaterialSet;

	private Grid2D m_location;

	public override ActorType ActorType => ActorType.GroundBuf;

	public override void Initialize(BattleActorInfo _1, bool _1 = true)
	{
		m_colliderFlagComponent = GetComponent<ColliderFlagComponent>();
		base.Initialize(_1);
		SceneActorMaterialHandle.EventOnValueChange += EventOnChangeMaterial;
		SceneActorMaterialHandle.IsActionEnd = false;
		m_battleSceneUnitMaterialSet = GetComponent<BattleSceneUnitMaterialSet>();
		UpdateTeamCampInfo();
		ShowOrHideActor(_1.IsVisible, _1: true);
	}

	public override void UnInitialize()
	{
		m_location = BattleActorInfo.Location;
		Action action = () =>
		{
			if (BattleSceneActorManager.Instance != null)
			{
				BattleSceneActorManager.Instance.UpdateOtherActorPhysicsHeight(m_location);
			}
		};
		Singleton<TimerManager>.Instance.Start(0f, action);
		base.UnInitialize();
		if (m_battleSceneUnitMaterialSet != null)
		{
			m_battleSceneUnitMaterialSet.SetMaterialToNormal();
			m_battleSceneUnitMaterialSet = null;
		}
		m_colliderFlagComponent = null;
	}

	protected override void UnInitMaterialHandle()
	{
		if (SceneActorMaterialHandle != null)
		{
			SceneActorMaterialHandle.EventOnValueChange -= EventOnChangeMaterial;
		}
		base.UnInitMaterialHandle();
	}

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType _1, float _1, params object[] _1)
	{
		switch (_1)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
		case SceneActorMaterialHandle.ActorMaterialType.Black:
			ShowOrHideActor(true, false);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Transparent:
			ShowOrHideActor(false, false);
			break;
		}
	}

	public override void ShowOrHideActor(bool _1, bool _1 = false)
	{
		bool flag = _1 && IsVisible;
		if (gameObject.activeInHierarchy != flag)
		{
			gameObject.SetActiveSafely(flag);
			if (m_colliderFlagComponent != null)
			{
				m_location = BattleActorInfo.Location;
				UpdateOtherActorPhysicsHeight();
			}
		}
	}

	public override void UpdateTeamCampInfo()
	{
		base.UpdateTeamCampInfo();
		if (m_battleSceneUnitMaterialSet != null)
		{
			if (TeamUtility.IsHostCamp(ActorId))
			{
				m_battleSceneUnitMaterialSet.SetMaterialToNormal();
			}
			else
			{
				m_battleSceneUnitMaterialSet.SetMaterialToDeBuff();
			}
		}
	}

	public override void AdjustActorPhysicsHeight()
	{
		SetActorPosition(SceneUtility.GetPhysicsPosition(transform.position, 1 << LayerMask.NameToLayer("Terrain")));
		if (m_colliderFlagComponent != null)
		{
			m_location = BattleActorInfo.Location;
			Singleton<TimerManager>.Instance.Start(0f, UpdateOtherActorPhysicsHeight);
		}
	}

	private void UpdateOtherActorPhysicsHeight()
	{
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.UpdateOtherActorPhysicsHeight(m_location);
		}
	}
}
