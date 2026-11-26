using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class NpcInOutComponent : WorldAppearCompoent, IUnitComponentUpdate, IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	private Camera m_CachedCamera;

	private bool m_IsWaitingShow;

	private bool m_IsDisappearOver = true;

	private bool m_IsShow;

	private bool m_IsDisappeared;

	private bool m_IsForcedShowNpc;

	private Action m_OnUnitExitComplete;

	private bool m_DisappearingTagAdded;

	bool IUnitComponentUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_OnUnitExitComplete = OnUnitExitComplete;
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		m_IsWaitingShow = false;
		m_IsDisappearOver = true;
		m_IsDisappeared = false;
		m_CachedCamera = null;
		m_IsForcedShowNpc = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsWaitingShow && IsCanShowOnCreate())
		{
			ShowOnCreateCheckPass();
		}
	}

	public override void OnEntityCreated()
	{
		m_IsShow = false;
		SetEntityHideState(hide: true);
		SetUnitVisibleState(visible: false, EEntityHideSource.WaitOfCameraMove);
		RefreshAppearState();
	}

	public override void OnEntityDestroyed()
	{
		ReleaseSTPPreBook(STPPreBookReleaseReason.OwnerDestroyed);
		AzurWorld.worldNpcMgr.ResetBornPosAtOnce(TargetUnit.WorldMapId);
		m_IsShow = false;
		m_IsWaitingShow = false;
		m_IsDisappearOver = true;
		m_IsDisappeared = false;
		SetUnitVisibleState(visible: true, EEntityHideSource.WaitOfCameraMove);
		SetUnitVisibleState(visible: false, EEntityHideSource.NpcExit);
	}

	protected override void RefreshAppearState()
	{
		base.RefreshAppearState();
		if (m_CanAppear)
		{
			SetUnitVisibleState(visible: true, EEntityHideSource.NpcExit);
			if (m_DisappearingTagAdded)
			{
				CancelUnitExit();
			}
			if (!m_IsForcedShowNpc && (HaveTimeCondition || IsRandomBorn))
			{
				if (!m_IsShow)
				{
					m_IsWaitingShow = true;
					SetEntityHideState(hide: true);
					SetUnitVisibleState(visible: false, EEntityHideSource.WaitOfCameraMove);
				}
			}
			else
			{
				m_IsShow = true;
				SetEntityHideState(hide: false);
				SetUnitVisibleState(visible: true, EEntityHideSource.WaitOfCameraMove);
			}
		}
		else if (HaveTimeCondition)
		{
			if (m_IsShow)
			{
				if (GameTime.IsInTimeSkip())
				{
					ReleaseSTPPreBook(STPPreBookReleaseReason.Disappeared);
					m_IsShow = false;
					SetEntityHideState(hide: true);
					SetUnitVisibleState(visible: false, EEntityHideSource.NpcExit);
				}
				else if (m_IsDisappearOver)
				{
					m_IsDisappearOver = false;
					ChangeDisappearTagAbility(isAdd: true);
				}
			}
		}
		else if (m_IsShow)
		{
			ReleaseSTPPreBook(STPPreBookReleaseReason.Disappeared);
			m_IsShow = false;
			SetEntityHideState(hide: true);
			SetUnitVisibleState(visible: false, EEntityHideSource.NpcExit);
		}
	}

	private void SetEntityHideState(bool hide)
	{
		if (!hide)
		{
			m_IsDisappeared = false;
		}
		if (TargetEntity != null)
		{
			EntityManager.SetEntityHide(TargetEntity, EEntityHideSource.WaitOfCameraMove, hide);
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitActiveStateChange, VarList.Get() < TargetUnit.id < TargetUnit.WorldMapId < !hide);
	}

	private void SetUnitVisibleState(bool visible, EEntityHideSource source)
	{
		if (visible)
		{
			m_IsDisappeared = false;
		}
		WorldUnit targetUnit = TargetUnit;
		if (targetUnit != null)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(visible, targetUnit.id, source);
		}
	}

	public void HideAndWaitCameraShow()
	{
		if (!m_IsForcedShowNpc)
		{
			m_IsShow = false;
			m_IsWaitingShow = true;
			SetEntityHideState(hide: true);
		}
	}

	private bool IsCanShowOnCreate()
	{
		Camera checkCamera = GetCheckCamera();
		if (checkCamera == null)
		{
			return true;
		}
		if (!(TargetUnit is WorldNpc worldNpc))
		{
			return true;
		}
		Vector3 zero = Vector3.zero;
		if (worldNpc.NpcInstanceType == EWorldNpcInstanceType.Entity)
		{
			if (!(worldNpc.WorldInstance is NpcEntity npcEntity))
			{
				return true;
			}
			zero = npcEntity.data.GetPosition();
		}
		else
		{
			if (worldNpc.NpcInstanceType != EWorldNpcInstanceType.VAT)
			{
				return true;
			}
			VATInstance vATInstance = worldNpc.WorldInstance as VATInstance;
			if (!vATInstance)
			{
				return true;
			}
			zero = vATInstance.transform.position;
		}
		Vector3 position = zero + 1f * Vector3.up;
		Vector3 vector = checkCamera.WorldToViewportPoint(position);
		return !(vector.x >= -0.05f) || !(vector.x <= 1.05f) || !(vector.y >= -0.2f) || !(vector.y <= 1.2f) || !(vector.z > -0.5f) || !(vector.z <= 30f);
	}

	private void ShowOnCreateCheckPass()
	{
		SetEntityHideState(hide: false);
		SetUnitVisibleState(visible: true, EEntityHideSource.WaitOfCameraMove);
		m_IsWaitingShow = false;
		m_IsShow = true;
	}

	private Camera GetCheckCamera()
	{
		if (m_CachedCamera == null)
		{
			m_CachedCamera = Camera.main;
		}
		return m_CachedCamera;
	}

	public void SetIsForcedShowNpc(bool value)
	{
		m_IsForcedShowNpc = value;
		if (m_CanAppear && m_IsForcedShowNpc)
		{
			m_IsWaitingShow = false;
			if (!m_IsShow)
			{
				m_IsShow = true;
				SetEntityHideState(hide: false);
				SetUnitVisibleState(visible: true, EEntityHideSource.WaitOfCameraMove);
			}
		}
	}

	public bool IsNeedDisappear()
	{
		return HaveTimeCondition;
	}

	public bool IsDisappearOver()
	{
		return m_IsDisappearOver;
	}

	public bool IsDisappeared()
	{
		return m_IsDisappeared;
	}

	public bool IsDisappearing()
	{
		return m_DisappearingTagAdded;
	}

	public void SetDisappearOver(bool value)
	{
		m_IsDisappearOver = value;
		if (m_IsDisappearOver)
		{
			ReleaseSTPPreBook(STPPreBookReleaseReason.Disappeared);
			m_IsDisappeared = true;
			m_IsShow = false;
			WorldHelper.FadeInEntity(TargetEntity, 0f);
			SetEntityHideState(hide: true);
			ChangeDisappearTagAbility(isAdd: false);
			RefreshAppearState();
		}
	}

	private void CancelUnitExit()
	{
		if (m_DisappearingTagAdded)
		{
			ReleaseSTPPreBook(STPPreBookReleaseReason.Cancelled);
			m_IsDisappearOver = true;
			if (TargetUnit is WorldNpc worldNpc)
			{
				worldNpc.StartFade(0f, isShow: true, null);
			}
			ChangeDisappearTagAbility(isAdd: false);
		}
	}

	public void SetUnitExitState(bool isExit, float fadeTime)
	{
		if (isExit && !m_DisappearingTagAdded)
		{
			return;
		}
		m_IsDisappearOver = isExit;
		if (m_IsDisappearOver)
		{
			ReleaseSTPPreBook(STPPreBookReleaseReason.Disappeared);
			m_IsDisappeared = true;
			m_IsShow = false;
			if (!(TargetUnit is WorldNpc worldNpc))
			{
				MJLog.LogError("NpcUnitExit: TargetUnit is not WorldNpc, WorldMapId: {0}", TargetUnit.WorldMapId, ELogModule.WorldNpc);
				return;
			}
			if (isExit)
			{
				worldNpc.StartFade(fadeTime, isShow: false, m_OnUnitExitComplete);
				return;
			}
			SetUnitVisibleState(visible: true, EEntityHideSource.NpcExit);
			worldNpc.StartFade(fadeTime, isShow: true, null);
		}
	}

	private void OnUnitExitComplete()
	{
		if (m_DisappearingTagAdded)
		{
			SetUnitVisibleState(visible: false, EEntityHideSource.NpcExit);
			if (TargetUnit is WorldNpc worldNpc)
			{
				worldNpc.StartFade(0f, isShow: true, null);
			}
			ChangeDisappearTagAbility(isAdd: false);
		}
	}

	private void ReleaseSTPPreBook(STPPreBookReleaseReason reason)
	{
		TargetUnit?.GetComponent<STPPreBookComponent>()?.ReleaseCurrent(reason);
	}

	public bool DebugForceGoHome()
	{
		if (!HaveTimeCondition)
		{
			return false;
		}
		if (!m_IsShow)
		{
			return false;
		}
		if (m_DisappearingTagAdded)
		{
			return false;
		}
		m_IsDisappearOver = false;
		ChangeDisappearTagAbility(isAdd: true);
		return true;
	}

	private void ChangeDisappearTagAbility(bool isAdd)
	{
		m_DisappearingTagAdded = isAdd;
		GraphComponent component = TargetUnit.GetComponent<GraphComponent>();
		if (component != null)
		{
			string name = "disappearing";
			if (isAdd)
			{
				component.AddTagAbility(name, GraphComponent.EGraphType.FSM);
			}
			else
			{
				component.RemoveTagAbility(name, GraphComponent.EGraphType.FSM);
			}
		}
		else
		{
			TargetEntity?.entity?.Transmit(isAdd ? ETransmitType.StartDisappear : ETransmitType.EndDisappear, null);
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(4, accumulateDeltaTimePerElement: false);
	}

	void IUnitBaseUpdate<IUnitComponentUpdate>.Update(in UpdateContext context)
	{
		OnUpdate(context.deltaTime);
	}
}
