using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class OpenChestState : BaseState
{
	private const float KickChestEndTime = 0.5f;

	private const float OpenChestEndTime = 1f;

	private const float MinExperienceBarEndTime = 1.5f;

	private const float MaxExperienceBarEndTime = 6f;

	protected const float CROSS_ANIM_TIME = 0.1f;

	protected const string OPEN_CHEST_ANIM = "Open";

	private float m_PassTime;

	private float m_ExperienceBarEndTime;

	private bool m_InputForbidden;

	private EOpenChestPhase m_OpenChestPhase;

	private List<CommonItem> m_Reward;

	private List<CommonItem> m_ExtraReward;

	private bool m_IsSkipDispatchSettleEvents;

	private Action m_OnExperienceBarCancelled;

	private int m_ResumeExperienceBarTimerId;

	private int m_ResumeSettleTimerId;

	protected override void EnterDefaultPose()
	{
		m_OpenChestPhase = EOpenChestPhase.KickChest;
		m_entity.entity.data.animator.CrossFade("Open", 0.1f);
	}

	public override void Enter(IFsmArgs args)
	{
		NotifyExperienceBarCancelled();
		StopResumeTimers();
		ResetRuntimeData();
		base.Enter(args);
		ForbidInput();
		m_Reward = new List<CommonItem>();
		m_ExtraReward = new List<CommonItem>();
		if (!(args is OpenChestArgs openChestArgs))
		{
			return;
		}
		m_OnExperienceBarCancelled = openChestArgs.onExperienceBarCancelled;
		if (openChestArgs.reward != null)
		{
			m_Reward.AddRange(openChestArgs.reward);
		}
		if (openChestArgs.extraReward != null)
		{
			m_ExtraReward.AddRange(openChestArgs.extraReward);
		}
		if (openChestArgs.targetTrans != null)
		{
			Vector3 position = openChestArgs.targetTrans.position;
			Vector3 position2 = m_entity.entity.data.GetPosition();
			Vector3 forward = new Vector3(position.x - position2.x, 0f, position.z - position2.z);
			if (forward.sqrMagnitude > 0.0001f)
			{
				Quaternion rotation = Quaternion.LookRotation(forward);
				m_entity.GetEntity<AliveEntity>()?.SetRotation(rotation);
			}
		}
		m_IsSkipDispatchSettleEvents = openChestArgs.isSkipDispatchSettleEvents;
	}

	public override void Leave(long toStateId)
	{
		TryResumeAfterInterrupt();
		base.Leave(toStateId);
		m_entity.entity.data.animator.CrossFade("Idle", 0.1f);
		RecoverInput();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_OpenChestPhase != EOpenChestPhase.None && m_OpenChestPhase != EOpenChestPhase.End)
		{
			m_PassTime += blackBoard.deltaTime;
			if (m_PassTime >= 0.5f && m_OpenChestPhase == EOpenChestPhase.KickChest)
			{
				m_OpenChestPhase = EOpenChestPhase.OpenChest;
				DispatchPhaseEvent(EWorldEvent.OnOpenChest);
			}
			if (m_PassTime >= 1f && m_OpenChestPhase == EOpenChestPhase.OpenChest)
			{
				m_OpenChestPhase = EOpenChestPhase.ExperienceBar;
				DispatchPhaseEvent(EWorldEvent.OnExperienceBar);
			}
			if (m_PassTime >= GetExperienceBarEndTime() && m_OpenChestPhase == EOpenChestPhase.ExperienceBar)
			{
				m_OpenChestPhase = EOpenChestPhase.End;
				DispatchSettleEvents();
				ClearRewards();
				m_entity.entity.state.ChangeState(EFsmStateType.Idle);
			}
		}
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_OpenChestPhase != EOpenChestPhase.None)
		{
			return m_OpenChestPhase == EOpenChestPhase.End;
		}
		return true;
	}

	public override bool ForceLeave(long toStateId)
	{
		if (m_OpenChestPhase != EOpenChestPhase.None && m_OpenChestPhase != EOpenChestPhase.End)
		{
			return false;
		}
		return base.ForceLeave(toStateId);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnReset()
	{
		StopResumeTimers();
		NotifyExperienceBarCancelled();
		ResetRuntimeData();
		ClearRewards();
		RecoverInput();
		base.OnReset();
	}

	private void ForbidInput()
	{
		if (!m_InputForbidden)
		{
			HeroEntity entity = m_entity.GetEntity<HeroEntity>();
			if (entity != null && entity.data.isMainControl)
			{
				m_InputForbidden = true;
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.OpenChest);
				InputManager.SetInputmap(EInputMapType.MainInputMap);
			}
		}
	}

	private void RecoverInput()
	{
		if (m_InputForbidden)
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest);
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
			m_InputForbidden = false;
		}
	}

	private float GetExperienceBarEndTime()
	{
		if (m_ExperienceBarEndTime > 0f)
		{
			return m_ExperienceBarEndTime;
		}
		m_ExperienceBarEndTime = Mathf.Clamp(TDGameTable.GetData("DUNGEON_OPEN_CHEST_INTERVAL").floatVal, 1.5f, 6f);
		return m_ExperienceBarEndTime;
	}

	private void TryResumeAfterInterrupt()
	{
		if (!IsMainControlHero())
		{
			NotifyExperienceBarCancelled();
		}
		else if (m_OpenChestPhase == EOpenChestPhase.None || m_OpenChestPhase == EOpenChestPhase.End)
		{
			ClearRewards();
		}
		else
		{
			if (m_Reward == null)
			{
				return;
			}
			if (m_OpenChestPhase == EOpenChestPhase.KickChest)
			{
				DispatchPhaseEvent(EWorldEvent.OnOpenChest);
			}
			if (m_OpenChestPhase != EOpenChestPhase.ExperienceBar)
			{
				float delay = Mathf.Max(0f, 1f - m_PassTime);
				m_ResumeExperienceBarTimerId = Schedule(delay, (float _) =>
				{
					if (IsMainControlHero())
					{
						DispatchPhaseEvent(EWorldEvent.OnExperienceBar);
					}
					else
					{
						NotifyExperienceBarCancelled();
					}
				});
			}
			float delay2 = Mathf.Max(0f, GetExperienceBarEndTime() - m_PassTime);
			m_ResumeSettleTimerId = Schedule(delay2, (float _) =>
			{
				if (IsMainControlHero())
				{
					DispatchSettleEvents();
				}
				StopResumeTimers();
				ClearRewards();
			});
		}
	}

	private void DispatchSettleEvents()
	{
		if (!IsMainControlHero())
		{
			return;
		}
		if (m_IsSkipDispatchSettleEvents)
		{
			MultipleCampaignRewardComponent.RefreshRewardStage();
			return;
		}
		List<CommonItem> value = m_Reward ?? new List<CommonItem>();
		VarList varList = VarList.Get();
		varList.AddObject(value);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestAcquire, varList);
		if (m_ExtraReward != null && m_ExtraReward.Count > 0)
		{
			VarList varList2 = VarList.Get();
			varList2.AddObject(m_ExtraReward);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustExtraChestAcquire, varList2);
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestSettle);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain");
		}
	}

	private void DispatchPhaseEvent(EWorldEvent evt)
	{
		if (!IsMainControlHero())
		{
			NotifyExperienceBarCancelled();
			return;
		}
		if (evt == EWorldEvent.OnOpenChest)
		{
			AudioManager.Play("Play_Motion_Battle_ImpactShort");
		}
		if (evt == EWorldEvent.OnExperienceBar)
		{
			m_OnExperienceBarCancelled = null;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(evt);
	}

	private void NotifyExperienceBarCancelled()
	{
		Action onExperienceBarCancelled = m_OnExperienceBarCancelled;
		m_OnExperienceBarCancelled = null;
		onExperienceBarCancelled?.Invoke();
	}

	private bool IsMainControlHero()
	{
		return m_entity.GetEntity<AliveEntity>()?.data.isMainControl ?? false;
	}

	private int Schedule(float delay, OnTimer callback)
	{
		if (delay <= 0f)
		{
			callback(0f);
			return 0;
		}
		return TimerMgr.instance.Once(callback, delay);
	}

	private void StopResumeTimers()
	{
		if (m_ResumeExperienceBarTimerId > 0)
		{
			TimerMgr.instance.Stop(m_ResumeExperienceBarTimerId);
			m_ResumeExperienceBarTimerId = 0;
		}
		if (m_ResumeSettleTimerId > 0)
		{
			TimerMgr.instance.Stop(m_ResumeSettleTimerId);
			m_ResumeSettleTimerId = 0;
		}
	}

	private void ResetRuntimeData()
	{
		m_PassTime = 0f;
		m_ExperienceBarEndTime = 0f;
		m_OpenChestPhase = EOpenChestPhase.None;
		m_IsSkipDispatchSettleEvents = false;
	}

	private void ClearRewards()
	{
		m_Reward = null;
		m_ExtraReward = null;
	}
}
