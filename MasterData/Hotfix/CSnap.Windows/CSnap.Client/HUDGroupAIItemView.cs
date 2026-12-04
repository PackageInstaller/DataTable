using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HUDGroupAIItemView : HUDGroupItemView
{
	[SerializeField]
	private Transform m_headTransform;

	private bool _headTransformValid;

	private bool _hasCheckedHeadTransform;

	public bool HeadTransformValid
	{
		get
		{
			if (!_hasCheckedHeadTransform)
			{
				if (m_headTransform == null)
				{
					m_headTransform = HUDGroupItemView.GetHeadTransform(OwnerEntityActor);
				}
				_headTransformValid = m_headTransform != null;
				_hasCheckedHeadTransform = true;
			}
			return _headTransformValid;
		}
	}

	public Transform HeadTransform
	{
		get
		{
			if (HeadTransformValid)
			{
				return m_headTransform;
			}
			return null;
		}
	}

	public override bool CullingGroupVisible
	{
		get
		{
			return _cullingGroupVisible;
		}
		set
		{
			if (IsInitBoundingSphere && OwnerEntity != null && _cullingGroupVisible != value)
			{
				_cullingGroupVisible = value;
				if (!_cullingGroupVisible)
				{
					SetTweenAlpha(0f);
				}
				if (warnItemView != null)
				{
					warnItemView.SetAlpha((CullingGroupVisible && CullingGroupLOD == 0) ? 1 : 0);
				}
			}
		}
	}

	public override int CullingGroupLOD
	{
		get
		{
			return _cullingGroupLOD;
		}
		set
		{
			if (IsInitBoundingSphere && OwnerEntity != null && _cullingGroupLOD != value)
			{
				_cullingGroupLOD = value;
				if (warnItemView != null)
				{
					warnItemView.SetAlpha((CullingGroupVisible && CullingGroupLOD == 0) ? 1 : 0);
				}
			}
		}
	}

	public override void OnCreate(uint ownerEntityId)
	{
		if (MonoSingleton<UIViewManager>.Instance == null || MonoSingleton<UIViewManager>.Instance.GetWorld() == null)
		{
			return;
		}
		base.OnCreate(ownerEntityId);
		if (OwnerEntity == null)
		{
			return;
		}
		IEntityActor entityActor = OwnerEntity.GetEntityActor<IEntityActor>();
		CharacterControllerProxy = entityActor as ITransformView;
		EntityActor entityActor2 = entityActor as EntityActor;
		if (entityActor2 != null)
		{
			MonsterHudLogicSocket monsterHudLogicSocket = entityActor2.FindLogicSocket<MonsterHudLogicSocket>();
			if ((object)monsterHudLogicSocket != null && monsterHudLogicSocket.BMeshLoadComplete)
			{
				m_headTransform = HUDGroupItemView.GetHeadTransform(entityActor2);
				_ = m_headTransform == null;
			}
		}
	}

	public override void Recycle()
	{
		m_headTransform = null;
		base.Recycle();
	}

	public override void DoRefresh(float deltaTime)
	{
		base.DoRefresh(deltaTime);
		Entity ownerEntity = OwnerEntity;
		AIReplicationStateComponent aIReplicationStateComponent = ((ownerEntity != null) ? ownerEntity.GetComponent<AIReplicationStateComponent>() : null);
		if (aIReplicationStateComponent == null)
		{
			return;
		}
		AICombatSate preCombatState = PreCombatState;
		if (preCombatState == AICombatSate.None || preCombatState == AICombatSate.Idle || preCombatState == AICombatSate.Investigation)
		{
			preCombatState = aIReplicationStateComponent.CurrentCombatState;
			if (preCombatState != AICombatSate.None && preCombatState != AICombatSate.Idle && preCombatState != AICombatSate.Investigation && OwnerEntity.GetEntityActor<IEntityActor>() is ITransformView transformView)
			{
				float3 position = transformView.GetPosition();
				OwnerWorld.GetService<IAudioService>(EServiceType.AudioService).PostEvent(OwnerWorld, "play_enemy_notice", position);
			}
		}
		PreCombatState = aIReplicationStateComponent.CurrentCombatState;
	}

	protected override float GetUIHeight()
	{
		if (HeadTransform != null)
		{
			return m_headTransform.position.y + OverrideUIHeight;
		}
		return base.GetUIHeight();
	}
}
