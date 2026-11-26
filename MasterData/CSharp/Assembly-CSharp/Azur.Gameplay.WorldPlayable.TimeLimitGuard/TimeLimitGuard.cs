using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.ScreenUI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.TimeLimitGuard;

public class TimeLimitGuard : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private static readonly HashSet<EAOICheckType> m_DisableCheckTypes = new HashSet<EAOICheckType>
	{
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc,
		EAOICheckType.ImportantMonster,
		EAOICheckType.RandomEvt,
		EAOICheckType.FlyMonster,
		EAOICheckType.PlayableMonster,
		EAOICheckType.OtherMonster
	};

	private const float FADE_EXTRA_TIME = 0.5f;

	private PlayableUnit m_PlayableUnit;

	private TimeLimitGuardInitData m_Data;

	private PlayableGuardTargetComponent m_GuardTargetComp;

	private PlayableMonsterWaveComponent m_MonsterWaveComp;

	private LangString m_ChallengeTargetWord;

	private ChallengeItemHpUpdateData m_ChallengeUpdateData;

	private float m_HpRatio;

	private bool m_IsFading;

	private float m_RemainFadeTime;

	private bool m_ClearEnemyGroup;

	private bool m_IsChallengeUIShown;

	private float m_NowTime;

	private bool m_HasClearWorld;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool initialized { get; private set; }

	public bool isGuardPlaying { get; private set; }

	public bool isSuccess { get; private set; }

	public int successScore { get; private set; }

	private string guardTargetAnimState => m_Data.guardTargetAnimState;

	public float guardFinishTime => m_Data.guardTime;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		}
		return m_ChallengeHandle;
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		StartInternal();
	}

	public void OnPlayableStop()
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
		UpdateTimer(deltaTime);
		CheckGuardTargetStatus();
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void Initialize(TimeLimitGuardInitData initData)
	{
		initialized = false;
		if (m_PlayableUnit == null)
		{
			MJLog.LogError("[限时守护] 未找到所属对应玩法实例,初始化失败！", ELogModule.Playable);
			return;
		}
		if (initData.guardTime <= 0f)
		{
			MJLog.LogError("[限时守护] 未正确配置守护时间,初始化失败！", ELogModule.Playable);
			return;
		}
		string playableUnitName = "限时守护";
		PlayableGuardTargetInitData initData2 = new PlayableGuardTargetInitData
		{
			playableUnitName = playableUnitName,
			guardTargetTag = initData.guardTargetTag,
			dummyGuardTargetTag = initData.dummyGuardTargetTag,
			playDummyTargetRepairAnim = initData.playDummyTargetRepairAnim,
			guardTargetAnimState = initData.guardTargetAnimState,
			guardTime = initData.guardTime,
			hideDummyEntity = true,
			onGuardTargetInstanceCreated = OnGuardTargetInstanceCreated,
			onGuardTargetDying = OnGuardTargetDying
		};
		m_GuardTargetComp = m_PlayableUnit.AddComponent<PlayableGuardTargetComponent>();
		if (!m_GuardTargetComp.Initialize(initData2))
		{
			return;
		}
		PlayableMonsterWaveInitData initData3 = new PlayableMonsterWaveInitData
		{
			playableUnitName = playableUnitName,
			monsterGroupIdList = new List<int>(initData.monsterGroupIdList),
			monsterSpawnIntervals = new List<float>(initData.monsterSpawnIntervals),
			onEnemyGroupCreated = OnEnemyGroupCreated,
			onAllWaveEnemyDying = OnAllWaveEnemyDying,
			onEnemyRemoved = OnEnemyRemoved
		};
		m_MonsterWaveComp = m_PlayableUnit.AddComponent<PlayableMonsterWaveComponent>();
		if (!m_MonsterWaveComp.Initialize(initData3))
		{
			ResetInitData();
			MJLog.LogError("[限时守护] 玩法未正确配置怪物组,找不到对应的怪物组子对象,初始化失败！", ELogModule.Playable);
			return;
		}
		m_ChallengeTargetWord = null;
		if (!string.IsNullOrEmpty(initData.challengeTargetWordKey))
		{
			m_ChallengeTargetWord = TDWordsTable.GetData(initData.challengeTargetWordKey).words;
			if (m_ChallengeTargetWord == null)
			{
				MJLog.LogError("[限时守护] 玩法未正确配置挑战UI word key,给定的Key找不到对应word,key:{0}！", initData.challengeTargetWordKey, ELogModule.Playable);
			}
		}
		if (initData.failHpRatio >= 1f || initData.failHpRatio < 0f)
		{
			ResetInitData();
			MJLog.LogError("[限时守护] 玩法未正确配置失败血量比率,配置值:{0},初始化失败", initData.failHpRatio, ELogModule.Playable);
		}
		else
		{
			m_Data = initData;
			initialized = true;
		}
	}

	public bool Start()
	{
		if (!initialized)
		{
			MJLog.LogError("[限时守护] 玩法未初始化，开始失败！", ELogModule.Playable);
			return false;
		}
		StartInternal();
		return true;
	}

	public void OnDummyTargetRepairedInput()
	{
		m_GuardTargetComp.OnDummyTargetRepaired();
	}

	public double GetGuardTargetAnimNormalizedTime()
	{
		if (m_GuardTargetComp.TryGetAnimStateNormalizedTime(out var stateNormalizedTime))
		{
			return stateNormalizedTime;
		}
		return m_NowTime / guardFinishTime;
	}

	private void OnGuardTargetInstanceCreated(EntityHandle guardTargetEntity)
	{
		m_GuardTargetComp.UpdateGuardTime(m_NowTime);
		if (!m_Data.disableBuiltinEntityTip)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(guardTargetEntity, ScreenUIDefine.EHideType.Time, guardFinishTime, 2);
		}
		ShowChallengeTargetUI();
		m_MonsterWaveComp.SetTargetEntityToAll(guardTargetEntity);
	}

	private void OnGuardTargetDying()
	{
		m_Data.onGuardTargetDead?.Invoke(this);
		OnGuardFail();
	}

	private void CheckGuardTargetStatus()
	{
		if (initialized && isGuardPlaying && !m_IsFading && m_GuardTargetComp?.monsterEntity != null)
		{
			AliveProperty aliveProperty = m_GuardTargetComp.monsterEntity.data.aliveProperty;
			m_HpRatio = aliveProperty.hpPercent;
			if (m_HpRatio <= m_Data.failHpRatio)
			{
				OnGuardFail();
			}
			else
			{
				UpdateChallengeTargetHp(Mathf.FloorToInt(aliveProperty.hp));
			}
		}
	}

	private void OnEnemyGroupCreated(EnemyGroupInstanceComponent enemyGroupInstanceComponent)
	{
		if (enemyGroupInstanceComponent != null && m_GuardTargetComp?.monsterEntity != null)
		{
			int entityId = m_GuardTargetComp.monsterEntity.data.entityId;
			m_MonsterWaveComp.SetTargetEntityToMonster(enemyGroupInstanceComponent.enemyGroup, entityId);
		}
	}

	private void OnAllWaveEnemyDying()
	{
		if (m_Data.autoSuccessAfterKillAllEnemy)
		{
			OnGuardSuccess();
		}
	}

	private void OnEnemyRemoved(EnemyGroupUnit enemyGroupUnit, int index)
	{
		if (!initialized || !isGuardPlaying || m_IsFading || enemyGroupUnit == null || m_Data.monsterKillTimeReductions == null || m_Data.monsterKillTimeReductions.Count == 0)
		{
			return;
		}
		EnemyUnit enemyUnitByEnemyIndex = enemyGroupUnit.GetEnemyUnitByEnemyIndex(index);
		if (enemyUnitByEnemyIndex == null)
		{
			return;
		}
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyUnitByEnemyIndex.EnemyPackId);
		if (!(data == null))
		{
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyId);
			if (!(data2 == null) && m_Data.monsterKillTimeReductions.TryGetValue((EMonsterType)data2.enemyType, out var value) && value > 0f)
			{
				UpdateTimer(value);
			}
		}
	}

	private void StartInternal()
	{
		if (initialized && !isGuardPlaying)
		{
			isSuccess = false;
			successScore = 0;
			isGuardPlaying = true;
			SetAoiCheckDisable(isDisable: true);
			InitAndStartGuardTimer();
			m_GuardTargetComp.StartGuardTarget();
			m_MonsterWaveComp.StartSpawning();
			ShowChallengeUI();
			DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
			m_OnStartEvent?.Invoke(this);
		}
	}

	private void ResetAll()
	{
		SetAoiCheckDisable(isDisable: false);
		CloseChallengeUI();
		ResetGuardData();
		ResetInitData();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	private void ResetInitData()
	{
		initialized = false;
		m_Data = default;
		m_GuardTargetComp?.Dispose();
		m_GuardTargetComp = null;
		m_MonsterWaveComp?.Dispose();
		m_MonsterWaveComp = null;
		m_ChallengeTargetWord = null;
		initialized = false;
		isSuccess = false;
	}

	private void ResetGuardData()
	{
		if (initialized && isGuardPlaying)
		{
			m_GuardTargetComp.ResetGuardData();
			m_MonsterWaveComp.ResetGuardData();
			m_ChallengeUpdateData?.Reset();
			m_NowTime = 0f;
			isGuardPlaying = false;
			m_IsFading = false;
			m_RemainFadeTime = 0f;
			m_ClearEnemyGroup = false;
			DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		}
	}

	private void OnHeroAllDead(BaseDriveArgs args)
	{
		if (isGuardPlaying)
		{
			OnGuardFail();
		}
	}

	private void OnGuardFail()
	{
		m_Data.onBeforeFail?.Invoke(this);
		SetChallengeTargetResult(success: false);
		m_ClearEnemyGroup = true;
		m_Data.onFail?.Invoke(this);
		OnGuardFinished();
	}

	private void OnGuardSuccess()
	{
		isSuccess = true;
		successScore = 0;
		if (m_Data.guardTargetHpRatioScoreDic != null)
		{
			float num = 1f;
			foreach (KeyValuePair<float, int> item in m_Data.guardTargetHpRatioScoreDic)
			{
				if (m_HpRatio <= item.Key && num > item.Key)
				{
					num = item.Key;
				}
			}
			if (m_Data.guardTargetHpRatioScoreDic.TryGetValue(num, out var value) && value > 0)
			{
				successScore = value;
			}
		}
		m_PlayableUnit?.SetFinishResultData((uint)successScore);
		SetChallengeTargetResult(success: true);
		m_Data.onSuccess?.Invoke(this);
		OnGuardFinished();
	}

	private void OnGuardFinished()
	{
		if (initialized && isGuardPlaying)
		{
			CloseChallengeUI();
			if (!m_Data.disableBuiltinEntityTip)
			{
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_GuardTargetComp.monsterEntity.data.entityId);
			}
			m_GuardTargetComp.StopGuardTarget();
			StartFade();
		}
	}

	private void StartFade()
	{
		if (m_ClearEnemyGroup)
		{
			m_IsFading = true;
			m_RemainFadeTime = 2f;
			m_MonsterWaveComp.StartFadeEnemy();
		}
		else
		{
			m_RemainFadeTime = 0f;
			OnFadeEnd();
		}
	}

	private void OnFadeEnd()
	{
		m_IsFading = false;
		ResetGuardData();
		SetAoiCheckDisable(isDisable: false);
		m_Data.onEnd?.Invoke(this);
		m_OnStopEvent?.Invoke(this, isSuccess);
	}

	private void SetAoiCheckDisable(bool isDisable)
	{
		if (m_HasClearWorld == isDisable)
		{
			return;
		}
		m_HasClearWorld = isDisable;
		foreach (EAOICheckType disableCheckType in m_DisableCheckTypes)
		{
			AzurWorld.AOI.SetCheckTypeDisable(m_HasClearWorld, disableCheckType, EAOIDisableType.ExceptIgnore, EAOIDisableReason.WorldPlayable);
		}
	}

	private void InitAndStartGuardTimer()
	{
		m_NowTime = 0f;
	}

	private void UpdateTimer(float deltaTime)
	{
		if (!initialized || !isGuardPlaying)
		{
			return;
		}
		float nowTime = m_NowTime;
		m_NowTime += deltaTime;
		if (m_IsFading)
		{
			m_RemainFadeTime -= deltaTime;
			if (m_RemainFadeTime <= 0f)
			{
				OnFadeEnd();
			}
			return;
		}
		UpdateTimerUi(deltaTime);
		m_GuardTargetComp.UpdateGuardTime(m_NowTime);
		m_MonsterWaveComp.UpdateSpawning(deltaTime);
		if (nowTime <= guardFinishTime && m_NowTime > guardFinishTime)
		{
			OnGuardSuccess();
		}
	}

	private void ShowChallengeUI()
	{
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		m_IsChallengeUIShown = true;
		m_ChallengeHandle.ClearTargets();
		m_ChallengeHandle.SetResetAction(OnChallengeReset);
		switch (m_Data.timerUIDisplayType)
		{
		case ETimerUIDisplayType.ChallengeTargetTimerUi:
		{
			TimeLimitInitData data = new TimeLimitInitData
			{
				startTipKey = m_Data.timeLimitStartTipKey,
				TimeLimit = guardFinishTime,
				DeadLineTime = m_Data.warnTime,
				manuelUpdate = true
			};
			m_ChallengeHandle.StartTimer(data, autoRun: true);
			break;
		}
		case ETimerUIDisplayType.CommonDungeonTimerUi:
		{
			DungeonTimerCountdownOption dungeonTimerCountdownOption = ClassManager.Get<DungeonTimerCountdownOption>();
			dungeonTimerCountdownOption.tipKey = m_Data.timeLimitStartTipKey;
			dungeonTimerCountdownOption.warnTime = (long)m_Data.warnTime * 1000;
			dungeonTimerCountdownOption.totalCountdownTime = (long)guardFinishTime * 1000;
			PageCommonDungeonTimerOption pageCommonDungeonTimerOption = ClassManager.Get<PageCommonDungeonTimerOption>();
			pageCommonDungeonTimerOption.moduleOption = dungeonTimerCountdownOption;
			if (UIManager.GetPage("pageCommonDungeonTimer") == null)
			{
				UIManager.Open<PageCommonDungeonTimer>(pageCommonDungeonTimerOption);
			}
			else
			{
				MJLog.LogError("限时守护使用了通用副本计时器显示模式,但是UI已经处于显示状态!无法正常显示", ELogModule.Playable);
			}
			VarList varList = VarList.Get() < 2;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStart, varList);
			break;
		}
		case ETimerUIDisplayType.CommonPlayableTimerUi:
		{
			PlayableTimerComponent obj = m_PlayableUnit?.GetComponent<PlayableTimerComponent>() ?? m_PlayableUnit?.AddComponent<PlayableTimerComponent>();
			obj?.InitTimer(EPlayTimerMode.CountDown, guardFinishTime, m_Data.warnTime, m_Data.timeLimitStartTipKey);
			obj?.StartTimer();
			break;
		}
		}
	}

	private void OnChallengeReset()
	{
		PlayableUnitHelper.ResetPlayableUnit(m_PlayableUnit);
	}

	private void CloseChallengeUI()
	{
		if (m_IsChallengeUIShown)
		{
			switch (m_Data.timerUIDisplayType)
			{
			case ETimerUIDisplayType.ChallengeTargetTimerUi:
				m_ChallengeHandle.StopTimer();
				break;
			case ETimerUIDisplayType.CommonDungeonTimerUi:
			{
				VarList varList = VarList.Get() < 2 < (long)(guardFinishTime * 1000f);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerStop, varList);
				UIManager.Close<PageCommonDungeonTimer>();
				break;
			}
			case ETimerUIDisplayType.CommonPlayableTimerUi:
			{
				PlayableTimerComponent playableTimerComponent = m_PlayableUnit?.GetComponent<PlayableTimerComponent>();
				playableTimerComponent?.StopTimer();
				playableTimerComponent?.SetTimerUIVisible(visible: false);
				break;
			}
			}
			if (m_ChallengeUpdateData != null)
			{
				m_ChallengeHandle.RemoveItem(m_ChallengeUpdateData.Id);
			}
			m_ChallengeHandle.CloseChallengeTarget();
			m_IsChallengeUIShown = false;
		}
	}

	private void UpdateTimerUi(float deltaTime)
	{
		float num = ((m_NowTime < guardFinishTime) ? m_NowTime : guardFinishTime);
		switch (m_Data.timerUIDisplayType)
		{
		case ETimerUIDisplayType.ChallengeTargetTimerUi:
			m_ChallengeHandle.TickTimer(deltaTime);
			break;
		case ETimerUIDisplayType.CommonDungeonTimerUi:
		{
			VarList varList = VarList.Get() < (long)(num * 1000f);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCommonDungeonTimerUpdate, varList);
			break;
		}
		case ETimerUIDisplayType.CommonPlayableTimerUi:
			break;
		}
	}

	private void ShowChallengeTargetUI()
	{
		if (m_ChallengeTargetWord != null && m_GuardTargetComp?.monsterEntity != null)
		{
			AliveProperty aliveProperty = m_GuardTargetComp.monsterEntity.data.aliveProperty;
			ChallengeItemHpInitData data = new ChallengeItemHpInitData
			{
				showMode = ChallengeItemHp.EHpShowMode.ContentFormat,
				Content = m_ChallengeTargetWord.value,
				itemType = EChallengeTargetItemType.TargetHp,
				maxHp = Mathf.FloorToInt(aliveProperty.maxHp),
				startHp = Mathf.FloorToInt(aliveProperty.hp)
			};
			if (m_ChallengeUpdateData == null)
			{
				m_ChallengeUpdateData = new ChallengeItemHpUpdateData();
			}
			m_ChallengeUpdateData.Reset();
			m_ChallengeUpdateData.Id = EnsureChallengeHandle().AddItem(data);
		}
	}

	private void UpdateChallengeTargetHp(int newHp)
	{
		if (m_ChallengeUpdateData != null && m_ChallengeUpdateData.Id != 0)
		{
			m_ChallengeUpdateData.curHp = newHp;
			m_ChallengeHandle.UpdateItemData(m_ChallengeUpdateData);
		}
	}

	private void SetChallengeTargetResult(bool success)
	{
		if (m_ChallengeUpdateData != null && m_ChallengeUpdateData.Id != 0)
		{
			if (success)
			{
				m_ChallengeUpdateData.sucFlag = true;
			}
			else
			{
				m_ChallengeUpdateData.failFlag = true;
			}
			m_ChallengeHandle.UpdateItemData(m_ChallengeUpdateData);
		}
	}
}
