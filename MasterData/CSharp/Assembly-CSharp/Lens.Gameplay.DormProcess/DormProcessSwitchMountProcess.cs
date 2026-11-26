using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessSwitchMountProcess : DormProcessProcess
{
	private List<Action> m_ActionList = new List<Action>();

	private int m_ActionIndex = -1;

	private bool m_NeedCheckGround;

	private Action m_CheckGroundCallback;

	private bool m_IsGround = true;

	private bool m_IsFormationReady = true;

	private float m_StartSwitchMainControlTime;

	public override void OnReset()
	{
		base.OnReset();
		m_ActionList.Clear();
		m_ActionIndex = -1;
		m_NeedCheckGround = false;
		m_CheckGroundCallback = null;
		m_IsGround = true;
		m_IsFormationReady = true;
		m_StartSwitchMainControlTime = 0f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_NeedCheckGround && m_CheckGroundCallback != null && EntityManager.ControllingEntity != null)
		{
			AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
			if ((entity != null && entity.data?.characterControlProperty?.characterMovement?.isGrounded == true) || (entity != null && entity.state?.IsSwimming() == true))
			{
				m_IsGround = true;
				m_NeedCheckGround = false;
				m_CheckGroundCallback();
				m_CheckGroundCallback = null;
			}
		}
		if (!m_IsFormationReady && Time.time - m_StartSwitchMainControlTime > 3f)
		{
			OnFormationReady();
		}
	}

	protected override void OnStart(VarList args = null)
	{
		m_ActionList.Clear();
		m_ActionList.Add(DealPlayerUnitChange);
		m_ActionList.Add(DealOnReady);
		m_ActionIndex = -1;
		CallNext();
	}

	private void CallNext()
	{
		m_ActionIndex++;
		if (m_ActionIndex <= m_ActionList.Count - 1)
		{
			m_ActionList.get_Item(m_ActionIndex)();
		}
	}

	private void DealPlayerUnitChange()
	{
		m_NeedCheckGround = false;
		m_IsGround = true;
		m_IsFormationReady = true;
		if (controller.storyType != EDormProcessType.NpcDialog || AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			CheckIsGroundAndFormationReady();
		}
	}

	private void OnFormationReady()
	{
		if (!m_IsFormationReady)
		{
			m_IsFormationReady = true;
			CheckIsGroundAndFormationReady();
		}
	}

	private void CheckIsGroundAndFormationReady()
	{
		if (m_IsFormationReady && m_IsGround)
		{
			CallNext();
		}
	}

	private void DealOnReady()
	{
		controller.SetStoryState(EDormProcessState.PrepareProcessEnd);
		state = EDormProcessProcessState.Ready;
	}

	public void Revert()
	{
		if (!isComplete)
		{
			if (controller.isForceDispose)
			{
				DealOnComplete();
				return;
			}
			m_ActionList.Clear();
			m_ActionList.Add(DealResumePlayerUnit);
			m_ActionList.Add(DealOnComplete);
			m_ActionIndex = -1;
			CallNext();
		}
	}

	private void DealResumePlayerUnit()
	{
		if (AzurWorld.playerMgr == null)
		{
			CallNext();
			return;
		}
		if (controller.storyType == EDormProcessType.NpcDialog && AzurWorld.playerMgr.myPlayerUnitAdapter != null && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			AzurWorld.StoryMgr.DisposePlayerUnitAdapter();
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
			AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit(null, isForce: false);
		}
		CallNext();
	}

	private void DealOnComplete()
	{
		controller.SetStoryState(EDormProcessState.RecoverProcessEnd);
		state = EDormProcessProcessState.Complete;
	}

	private bool IsNeedHidePet()
	{
		if (controller.storyType != EDormProcessType.NormalStory && controller.storyType != EDormProcessType.NpcDialog && controller.storyType != EDormProcessType.TimelineStory)
		{
			return controller.storyType == EDormProcessType.Video;
		}
		return true;
	}
}
