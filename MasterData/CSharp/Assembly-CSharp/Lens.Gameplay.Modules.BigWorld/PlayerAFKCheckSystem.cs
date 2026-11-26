using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerAFKCheckSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_playerEntity;

	private bool m_isReady;

	private bool m_checking;

	private float m_checkAFKTime;

	private float m_duration;

	private HashSet<EInputKeyType> m_registerKeys = new HashSet<EInputKeyType>();

	private List<EInputKeyType> m_defInput = new List<EInputKeyType>
	{
		EInputKeyType.EMainAttack,
		EInputKeyType.EMainSkill,
		EInputKeyType.EMainEvade,
		EInputKeyType.EMainJump,
		EInputKeyType.EMainCountermeasures,
		EInputKeyType.EMainSwitchHero1,
		EInputKeyType.EMainSwitchHero2,
		EInputKeyType.EMainSwitchHero3,
		EInputKeyType.EMainSwitchHero4
	};

	public override string className { get; set; } = "PlayerAFKCheckSystem";

	public override bool isUpdateFrameAble { get; }

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		m_checkAFKTime = TDGameTable.GetData("AUTOFIGHT_RECOVER_TIME").intVal;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeAutoBattleCheckOpen, OnAutoBattleUIOpen);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeAutoBattleCheckClose, OnAutoBattleUIClose);
	}

	public override void OnReset()
	{
		UnregisterKeyListener();
		m_checking = false;
		m_checkAFKTime = 0f;
		m_duration = 0f;
		m_registerKeys.Clear();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeAutoBattleCheckOpen, OnAutoBattleUIOpen);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeAutoBattleCheckClose, OnAutoBattleUIClose);
	}

	private void RegisterKeyListener()
	{
		if (m_isReady)
		{
			return;
		}
		m_isReady = true;
		m_registerKeys.Clear();
		foreach (EInputKeyType item in m_defInput)
		{
			m_registerKeys.Add(item);
			InputManager.AddKeyListener(item, OnKeyInput);
		}
		InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMoveInput);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.SwitchFormationIndex, OnUISwitchFormationIndex);
	}

	private void UnregisterKeyListener()
	{
		if (!m_isReady)
		{
			return;
		}
		m_isReady = false;
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMoveInput);
		foreach (EInputKeyType registerKey in m_registerKeys)
		{
			InputManager.RemoveKeyListener(registerKey, OnKeyInput);
		}
		m_registerKeys.Clear();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.SwitchFormationIndex, OnUISwitchFormationIndex);
	}

	private void OnAutoBattleUIOpen(EWorldEvent id, VarList args)
	{
		RegisterKeyListener();
		SetHeroBehaviorState(state: true);
	}

	private void OnAutoBattleUIClose(EWorldEvent id, VarList args)
	{
		StopCheck();
		UnregisterKeyListener();
		SetHeroBehaviorState(state: false);
	}

	private void OnUISwitchFormationIndex(EWorldEvent id, VarList args)
	{
		if (m_checking)
		{
			m_duration = 0f;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
		}
		else
		{
			StartCheck();
			SetHeroBehaviorState(state: false);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_checking && !TimeManager.pause)
		{
			m_duration += TimeManager.globalDeltaTime;
			if (m_duration >= m_checkAFKTime)
			{
				StopCheck();
				SetHeroBehaviorState(state: true);
			}
		}
	}

	public override bool CheckDirty()
	{
		return m_playerEntity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	private void OnMoveInput(Vector2 axis)
	{
		if (!(axis == Vector2.zero))
		{
			if (m_checking)
			{
				m_duration = 0f;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
			}
			else
			{
				StartCheck();
				SetHeroBehaviorState(state: false);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
			}
		}
	}

	private void OnKeyInput(bool isPress)
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		if (entity == null || !entity.data.playerMouseLock)
		{
			if (m_checking)
			{
				m_duration = 0f;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
			}
			else
			{
				StartCheck();
				SetHeroBehaviorState(state: false);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PlayerOperaRefreshAutoFight);
			}
		}
	}

	private void StartCheck()
	{
		m_duration = 0f;
		m_checking = true;
	}

	private void StopCheck()
	{
		m_checking = false;
	}

	private void SetHeroBehaviorState(bool state)
	{
		m_playerEntity.GetEntity<PlayerEntity>()?.data.SetIsAFK(state);
		if (m_playerEntity.GetData<PlayerData>()?.controllingEntity?.entity != null)
		{
			CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
			commonValueTransmitArgs.SetBool(state);
			m_playerEntity.GetData<PlayerData>()?.controllingEntity.entity.Transmit(ETransmitType.HeroAutoFightStateChange, commonValueTransmitArgs);
			ClassManager.Free(commonValueTransmitArgs);
		}
	}
}
